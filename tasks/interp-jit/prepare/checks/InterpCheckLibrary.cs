// Code that the interpreter runs. Every public static method without parameters is one check. It returns a value that must not
// depend on how the code is run. The host calls every check many times and compares the values with those of the JIT.
using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

public struct S1 { public byte A; }
public struct S2 { public short A; }
public struct S3 { public byte A, B, C; }
public struct S4 { public float A; }
public struct S5 { public byte A, B, C, D, E; }
public struct S8 { public int A, B; }
public struct S8F { public float A, B; }
public struct S8D { public double A; }
public struct S12 { public float X, Y, Z; }
public struct S16 { public long A, B; }
public struct S16D { public double A, B; }
public struct S16R { public object R; public int N; }
public struct S24 { public long A; public string S; public double D; }
public struct S32 { public double A, B, C, D; }
public struct S40 { public S16R R; public S24 T; }
[StructLayout(LayoutKind.Explicit)] public struct SU { [FieldOffset(0)] public int I; [FieldOffset(0)] public float F; [FieldOffset(4)] public int J; }
public enum E8 : byte { A = 1, B = 200 }
public enum E64 : long { A = -5, B = long.MaxValue }
public interface IShape { double Area(); int Id { get; } S24 Info(S12 at); }
public interface IVariant<out T> { T Get(); }

public static class Bridge // implemented by the host, so that calls cross the border between interpreted and compiled code in both directions
{
    public static IHost Host = null!;
}
public delegate S24 StructCall(S3 a, float b, S16D c, long d, S5 e, double f, S32 g, byte h);
public interface IHost
{
    S1 M1(S1 a); S2 M2(S2 a, S1 b); S3 M3(int x, S3 a); S4 M4(S4 a, double d); S5 M5(S5 a); S8 M8(S8 a, S8F b); S8F M8F(S8F a, int i); S8D M8D(S8D a, float f);
    S12 M12(S12 a, S12 b); S16 M16(long x, S16 a); S16D M16D(S16D a, S4 f); S16R M16R(S16R a); S24 M24(S24 a, S1 b); S32 M32(S32 a, S32 b, float f); S40 M40(S40 a);
    double Mix(byte a, short b, int c, long d, float e, double f, sbyte g, ushort h, uint i, ulong j, bool k, char l, E8 m, E64 n);
    ref int Ref(int[] a, int i); T Echo<T>(T value); T[] Fill<T>(T value, int n); S24 Callback(StructCall f, int n); int Throw(int n); long Sum(ReadOnlySpan<int> s); Vector128Pair V(Vector2 a, Vector3 b, Vector4 c);
    StructCall Compiled { get; }
}
public struct Vector128Pair { public Vector4 A; public Vector3 B; }

public static unsafe class Checks
{
    static long H(long h, long v) => (h ^ v) * 1099511628211L + (h >> 29);
    static long H(long h, double v) => H(h, BitConverter.DoubleToInt64Bits(v));
    static long H(long h, string s) { foreach (char c in s) h = H(h, (long)c); return h; }

    // --- calls and structs -------------------------------------------------------------------------------------------------------------------
    static S3 Local(S3 a, S1 b) => new S3 { A = a.C, B = (byte)(a.A + b.A), C = a.B };
    static S24 LocalBig(S24 a, S5 b, float f) => new S24 { A = a.A + b.E, S = a.S + b.A, D = a.D * f };
    static S24 Target(S3 a, float b, S16D c, long d, S5 e, double f, S32 g, byte h) => new S24 { A = a.A + d + e.E + h, S = $"{b}{c.B}", D = c.A + f + g.D };

    public static long StructsToCompiled()
    {
        IHost h = Bridge.Host; long r = 1;
        r = H(r, h.M1(new S1 { A = 250 }).A); r = H(r, h.M2(new S2 { A = -7 }, new S1 { A = 3 }).A);
        S3 s3 = h.M3(5, new S3 { A = 1, B = 2, C = 255 }); r = H(r, s3.A * 65536 + s3.B * 256 + s3.C); r = H(r, (double)h.M4(new S4 { A = 1.5f }, 2.25).A);
        S5 s5 = h.M5(new S5 { A = 1, B = 2, C = 3, D = 4, E = 5 }); r = H(r, s5.A + s5.B * 10 + s5.C * 100 + s5.D * 1000 + s5.E * 10000);
        S8 s8 = h.M8(new S8 { A = -1, B = 7 }, new S8F { A = 0.5f, B = 8 }); r = H(H(r, (long)s8.A), (long)s8.B); S8F f = h.M8F(new S8F { A = 3, B = 4 }, 9); r = H(H(r, (double)f.A), (double)f.B);
        r = H(r, h.M8D(new S8D { A = Math.PI }, 2).A); S12 v = h.M12(new S12 { X = 1, Y = 2, Z = 3 }, new S12 { X = 4, Y = 5, Z = 6 }); r = H(H(H(r, (double)v.X), (double)v.Y), (double)v.Z);
        S16 s16 = h.M16(11, new S16 { A = long.MinValue, B = 5 }); r = H(H(r, s16.A), s16.B); S16D d = h.M16D(new S16D { A = 0.1, B = 0.2 }, new S4 { A = 3 }); r = H(H(r, d.A), d.B);
        S16R o = h.M16R(new S16R { R = "text", N = 4 }); r = H(H(r, (string)o.R), (long)o.N); S24 b = h.M24(new S24 { A = 1, S = "s", D = 2 }, new S1 { A = 9 }); r = H(H(H(r, b.A), b.S), b.D);
        S32 q = h.M32(new S32 { A = 1, B = 2, C = 3, D = 4 }, new S32 { A = 5, B = 6, C = 7, D = 8 }, 0.5f); r = H(H(H(H(r, q.A), q.B), q.C), q.D);
        S40 z = h.M40(new S40 { R = new S16R { R = "abc", N = 1 }, T = new S24 { A = 2, S = "def", D = 3 } }); r = H(H(H(r, (string)z.R.R), z.T.S), z.T.D);
        return H(r, h.Mix(255, -2, 3, -4, 5.5f, 6.25, -7, 65535, 4000000000, ulong.MaxValue, true, 'x', E8.B, E64.B));
    }
    public static long StructsFromCompiled() { S24 a = Bridge.Host.Callback(Target, 20); return H(H(H(1, a.A), a.S), a.D); }
    public static long StructsThroughDelegates()
    {
        StructCall a = Target, b = Bridge.Host.Compiled; long r = 3;
        foreach (StructCall c in new[] { a, b, a + b, b + a }) { S24 x = c(new S3 { A = 3 }, 1.5f, new S16D { A = 2, B = 4 }, 9, new S5 { E = 6 }, 7.5, new S32 { D = 8 }, 255); r = H(H(H(r, x.A), x.S), x.D); }
        return r;
    }
    public static long StructsInside()
    {
        S3 a = new S3 { A = 1, B = 2, C = 3 }; S24 b = new S24 { A = 1, S = "", D = 1 };
        for (int i = 0; i < 20; i++) { a = Local(a, new S1 { A = (byte)i }); b = LocalBig(b, new S5 { A = (byte)(i % 10), E = a.B }, 1.25f); }
        SU u = default; u.F = 1.0f; u.J = 5; S40[] arr = new S40[4]; arr[2].T.S = "z"; arr[2].R.N = u.I; S40 copy = arr[2]; arr[2].R.N = 0;
        return H(H(H(H(H(1, (long)(a.A + a.B * 256 + a.C * 65536)), b.A), b.S), b.D), (long)copy.R.N + u.J);
    }
    public static long Vectors()
    {
        Vector128Pair p = Bridge.Host.V(new Vector2(1, 2), new Vector3(3, 4, 5), new Vector4(6, 7, 8, 9)); Vector3 v = Vector3.Cross(p.B, new Vector3(1, 0, 2)) + Vector3.Normalize(p.B);
        Quaternion q = Quaternion.CreateFromAxisAngle(Vector3.UnitY, 0.5f); v = Vector3.Transform(v, q); Matrix4x4 m = Matrix4x4.CreateRotationX(0.25f) * Matrix4x4.CreateTranslation(1, 2, 3); v = Vector3.Transform(v, m);
        return H(H(H(H(1, (long)MathF.Round(v.X * 1000)), (long)MathF.Round(v.Y * 1000)), (long)MathF.Round(v.Z * 1000)), (double)p.A.W);
    }
    public static long Refs()
    {
        int[] a = { 1, 2, 3, 4 }; ref int r = ref Bridge.Host.Ref(a, 2); r += 40; Swap(ref a[0], ref a[3]); Out(out int x, out string s); Span<int> span = a; span[1..3].Reverse();
        int* p = stackalloc int[16]; for (int i = 0; i < 16; i++) p[i] = i * i; fixed (int* q = a) *(q + 1) += p[5];
        return H(H(H(H(H(H(1, (long)a[0]), (long)a[1]), (long)a[2]), (long)a[3]), (long)x), s) + Bridge.Host.Sum(a) + Bridge.Host.Sum(new ReadOnlySpan<int>(p, 16));
    }
    static void Swap<T>(ref T a, ref T b) { T t = a; a = b; b = t; }
    static void Out(out int x, out string s) { x = 17; s = "out"; }

    // --- numbers -----------------------------------------------------------------------------------------------------------------------------
    static readonly long[] L = { 0, 1, -1, 2, 7, -13, 127, 128, 255, 256, 32767, 65536, int.MaxValue, int.MinValue, uint.MaxValue, 1L << 40, long.MaxValue, long.MinValue, 0x123456789ABCDEF0 };
    static readonly double[] D = { 0, -0.0, 1, -1, 0.5, 1.5, 2.5, -2.5, 1e-300, 1e300, 123456.789, 2147483647.5, -2147483649.0, 4294967296.5, 9.3e18, double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.Epsilon };
    static long Try(Func<long> f) { try { return f(); } catch (Exception e) { return e.GetType().Name.Length * 1000003L + 1; } }
    public static long Integers()
    {
        long r = 1;
        foreach (long a in L) foreach (long b in L)
        {
            r = H(r, a + b); r = H(r, a * b); r = H(r, a - b); r = H(r, a & b | ~a ^ b); r = H(r, a << (int)b); r = H(r, a >> (int)b); r = H(r, a >>> (int)b); r = H(r, (a < b ? 1 : 0) + (a >= b ? 2 : 0) + ((ulong)a < (ulong)b ? 4 : 0) + ((int)a > (int)b ? 8 : 0) + ((uint)a <= (uint)b ? 16 : 0));
            int x = (int)a, y = (int)b; r = H(r, (long)(x + y)); r = H(r, (long)(x * y)); r = H(r, (long)(x << y)); r = H(r, (long)(x >> y)); r = H(r, (long)((uint)x >> y)); r = H(r, (long)(short)x + (sbyte)y + (byte)x + (ushort)y);
            r = H(r, Math.BigMul((ulong)a, (ulong)b, out ulong low) > 5 ? 1L : 2L); r = H(r, (long)low);
            r = H(r, Try(() => a / b)); r = H(r, Try(() => a % b)); r = H(r, Try(() => (int)a / (int)b)); r = H(r, Try(() => (int)a % (int)b)); r = H(r, Try(() => (long)((ulong)a / (ulong)b))); r = H(r, Try(() => (uint)a % (uint)b));
            r = H(r, Try(() => checked(a + b))); r = H(r, Try(() => checked(a * b))); r = H(r, Try(() => checked((int)a - (int)b))); r = H(r, Try(() => checked((int)a * (int)b))); r = H(r, Try(() => (long)checked((ulong)a * (ulong)b))); r = H(r, Try(() => checked((byte)a))); r = H(r, Try(() => checked((int)a))); r = H(r, Try(() => checked((uint)b)));
        }
        return r;
    }
    public static long Floats()
    {
        long r = 1;
        foreach (double a in D)
        {
            r = H(r, (long)(int)a); r = H(r, (long)a); r = H(r, (long)(uint)a); r = H(r, (long)(ulong)a); r = H(r, (long)(byte)Math.Clamp(a, 0, 255)); r = H(r, (double)(float)a); r = H(r, Math.Floor(a)); r = H(r, Math.Round(a)); r = H(r, Math.Truncate(a)); r = H(r, Math.Abs(a)); r = H(r, double.IsNaN(a) ? 1L : 2L);
            r = H(r, Try(() => checked((int)a))); r = H(r, Try(() => checked((long)a))); r = H(r, Try(() => (long)checked((ulong)a)));
            foreach (double b in D) { double s = a + b, m = a * b; r = H(r, double.IsNaN(s) ? 0 : s); r = H(r, double.IsNaN(m) ? 0 : m); double q = a / b; r = H(r, double.IsNaN(q) ? 0 : q); r = H(r, (a < b ? 1 : 0) + (a >= b ? 2 : 0) + (a == b ? 4 : 0) + (a != b ? 8 : 0) + (!(a > b) ? 16 : 0)); float f = (float)a - (float)b; r = H(r, float.IsNaN(f) ? 0L : (long)BitConverter.SingleToInt32Bits(f)); }
        }
        foreach (long v in L) { r = H(r, (double)v); r = H(r, (double)(float)v); r = H(r, (double)(ulong)v); r = H(r, (double)(uint)v); }
        return r;
    }
    public static long Bits() { long r = 1; foreach (long a in L) { r = H(r, BitOperations.LeadingZeroCount((ulong)a) * 100 + BitOperations.TrailingZeroCount(a)); r = H(r, BitOperations.LeadingZeroCount((uint)a) * 100 + BitOperations.TrailingZeroCount((int)a)); r = H(r, BitOperations.PopCount((ulong)a) * 100 + BitOperations.PopCount((uint)a)); r = H(r, (long)BitOperations.RotateLeft((ulong)a, 13)); r = H(r, (long)BitOperations.RotateRight((uint)a, 7)); } return r; }
    public static string Decimals() { decimal a = 1.1m; for (int i = 1; i < 25; i++) a = a * 1.37m - i / 3m; BigInteger b = BigInteger.One; for (int i = 1; i < 40; i++) b = b * i + 7; return a.ToString(System.Globalization.CultureInfo.InvariantCulture) + " " + b; }

    // --- objects -----------------------------------------------------------------------------------------------------------------------------
    abstract class Shape : IShape { static int s_next; public int Id { get; } = Interlocked.Increment(ref s_next) & 0; public abstract double Area(); public virtual S24 Info(S12 at) => new S24 { A = 1, S = GetType().Name, D = at.X * Area() }; }
    class Square(double a) : Shape { public override double Area() => a * a; }
    sealed class Circle(double r) : Shape, IComparable<Circle> { public override double Area() => r * r * 3; public override S24 Info(S12 at) { S24 b = base.Info(at); b.A = 2; return b; } public int CompareTo(Circle? o) => Area().CompareTo(o!.Area()); }
    class Variant<T>(T value) : IVariant<T> { public T Get() => value; }
    class Node<T> { public T Value = default!; public Node<T>? Next; public static int Count; public V Visit<V>(Func<T, V> f) { Count++; return f(Value); } public virtual string Name<U>() => typeof(T).Name + typeof(U).Name; }
    class Node2<T> : Node<T> { public override string Name<U>() => "2" + base.Name<U>() + typeof(List<U>).GetGenericArguments()[0].Name; }
    public static long Virtuals()
    {
        IShape[] a = { new Square(2), new Circle(3), new Square(1.5), new Circle(0.5) }; long r = 1;
        for (int i = 0; i < 40; i++) { IShape s = a[i % 4]; S24 x = s.Info(new S12 { X = i }); r = H(H(H(H(r, x.A + s.Id), x.S), x.D), s.Area()); r = H(r, s is Circle c ? c.CompareTo(new Circle(1)) : (s as Square)!.GetHashCode() * 0L); }
        IVariant<object> v = new Variant<string>("variant"); return H(r, (string)v.Get());
    }
    public static string Generics()
    {
        var a = new Node<int> { Value = 3 }; var b = new Node2<string> { Value = "x" }; var c = new Node2<S24> { Value = new S24 { S = "deep", A = 9 } }; Node<string> d = b;
        return a.Visit(x => x * 2.5) + d.Visit(x => x + "y") + c.Visit(x => x.S + x.A) + a.Name<string>() + d.Name<S8>() + c.Name<object>() + Bridge.Host.Echo(new S16 { A = 5 }).A + Bridge.Host.Echo("e") + string.Join(",", Bridge.Host.Fill((byte)7, 3)) + Bridge.Host.Fill(new S24 { S = "q" }, 2)[1].S + Default<S5>() + Default<string>() + (Node<S24>.Count > 0);
    }
    static string Default<T>() => default(T) is null ? "null" : typeof(T).Name;
    public static long Boxing() { object[] a = { 1, 2L, 3.5, "s", E8.B, E64.A, new S16 { A = 4 }, (int?)5, 'c' }; long r = 1; foreach (object o in a) r = H(r, o switch { int i => i, long l => l * 3, double d => (long)(d * 2), string s => s.Length, E8 e => (long)e, E64 e => (long)e, S16 s => s.A, _ => 99 }); int? n = null, m = 4; r = H(r, (long)((n ?? 7) + m!.Value + (n + m ?? 100))); r = H(r, a[4].ToString() + a[5] + a[4].Equals(E8.B)); return r; }
    public static long Arrays()
    {
        int[,] m = new int[5, 7]; long[,,] c = new long[2, 3, 4]; int[][] j = new int[4][]; for (int i = 0; i < 5; i++) for (int k = 0; k < 7; k++) m[i, k] = i * k; for (int i = 0; i < 24; i++) c[i / 12, i / 4 % 3, i % 4] = i; long r = 1;
        foreach (int x in m) r = H(r, (long)x); foreach (long x in c) r = H(r, x); for (int i = 0; i < 4; i++) { j[i] = new int[i + 1]; j[i][i] = i; r = H(r, (long)j[i].Length + j[i][^1]); }
        object[] o = new string[2]; r = H(r, Try(() => { o[0] = "ok"; o[1] = new object(); return 1; })); r = H(r, Try(() => j[2][3])); r = H(r, Try(() => m[5, 0])); r = H(r, Try(() => new int[(int)L[2]].Length)); r = H(r, Try(() => ((string)(object)j).Length)); r = H(r, Try(() => ((string?)null)!.Length));
        short[] s = { -1, 2 }; byte[] b = { 200, 1 }; bool[] t = { true, false }; char[] ch = { 'a' }; float[] f = { 1.5f }; s[1]--; b[0] += 100; ch[0]++; f[0] *= 2; t[1] |= t[0]; return H(H(H(r, (long)(s[0] + s[1] + b[0] + ch[0])), (double)f[0]), t[1] ? 1L : 0L);
    }
    static int s_static = Init(5); [ThreadStatic] static int t_thread; static S24 s_struct; static readonly Dictionary<string, int> s_map = new() { ["a"] = 1, ["b"] = 2 };
    static int Init(int x) => x * 3;
    static class Late { public static readonly int Value = Fail(); static int Fail() => throw new InvalidOperationException("late"); }
    public static long Statics() { s_static = 15; t_thread = 0; for (int i = 0; i < 10; i++) { s_static += i; t_thread += i * 2; s_struct.A = i; s_struct.S = "st" + i; } int other = 0; Thread t = new Thread(() => { t_thread += 3; other = t_thread; }); t.Start(); t.Join(); return H(H(H(H(1, (long)s_static), (long)(t_thread * 100 + other)), s_struct.S), Try(() => Late.Value)) + s_map["b"]; }

    // --- control flow and exceptions ---------------------------------------------------------------------------------------------------------
    static int Deep(int n, StringBuilder log) { try { if (n == 0) throw new ArgumentException("deep"); return Deep(n - 1, log) + 1; } finally { log.Append(n); } }
    public static string Exceptions()
    {
        var log = new StringBuilder();
        for (int i = 0; i < 4; i++)
        {
            try { try { if (i == 0) Deep(5, log); if (i == 1) Bridge.Host.Throw(3); if (i == 2) { object o = "x"; log.Append((int)o); } if (i == 3) checked { int m = int.MaxValue; m += i; log.Append(m); } } catch (ArgumentException e) when (Filter(e, log)) { log.Append("[A").Append(e.Message); throw new Exception("outer", e); } catch (InvalidCastException) { log.Append("[C"); throw; } finally { log.Append('F'); } }
            catch (Exception e) { log.Append(e.GetType().Name).Append(e.InnerException?.Message).Append(e.StackTrace!.Contains(nameof(Exceptions)) ? '+' : '-').Append(']'); }
        }
        foreach (int x in Iterate(log)) if (x == 3) break;
        return log.ToString();
    }
    static bool Filter(Exception e, StringBuilder log) { log.Append('?'); return e.Message.Length < 10; }
    static IEnumerable<int> Iterate(StringBuilder log) { try { for (int i = 0; ; i++) yield return i; } finally { log.Append("disposed"); } }
    public static long Switches() { long r = 1; for (int i = -2; i < 14; i++) { r = H(r, i switch { 0 => 5, 1 => 7, 2 => 1, 3 => 9, 4 => 12, 5 => 3, 6 => 8, 100 => 4, < 0 => -1, _ => 0 }); r = H(r, ("k" + i) switch { "k1" => 1, "k2" => 2, "k3" => 3, "k4" => 4, "k5" => 5, "k6" => 6, "k7" => 7, _ => 0 }); int n = 0; do { if (n == i) { n += 2; continue; } if (n > 9) goto done; n++; } while (n < 12); done: r = H(r, (long)n); } return r; }
    public static long Recursion() { static int Fib(int n) => n < 2 ? n : Fib(n - 1) + Fib(n - 2); static int Ack(int m, int n) => m == 0 ? n + 1 : n == 0 ? Ack(m - 1, 1) : Ack(m - 1, Ack(m, n - 1)); return Fib(15) * 1000L + Ack(2, 9); }

    // --- framework ---------------------------------------------------------------------------------------------------------------------------
    public static string Collections()
    {
        var d = new Dictionary<S16, S24>(); for (int i = 0; i < 50; i++) d[new S16 { A = i % 17, B = i % 3 }] = new S24 { A = i }; var h = new HashSet<string>(); var q = new PriorityQueue<int, double>(); var sorted = new SortedDictionary<int, string>(); for (int i = 0; i < 30; i++) { h.Add((i * 7 % 11).ToString()); q.Enqueue(i, Math.Sin(i)); sorted[i * 13 % 31] = "v" + i; }
        var list = Enumerable.Range(0, 40).Select(i => new S8 { A = i * 17 % 23, B = i }).ToList(); list.Sort((x, y) => x.A != y.A ? x.A.CompareTo(y.A) : y.B.CompareTo(x.B));
        return d.Count + "|" + d.Values.Sum(x => x.A) + "|" + string.Join("", h) + "|" + q.Dequeue() + q.Dequeue() + "|" + string.Join(",", sorted.Values.Take(5)) + "|" + string.Join(",", list.Where(x => x.B % 5 == 0).Select(x => x.A)) + "|" + list.GroupBy(x => x.A % 4).OrderBy(g => g.Key).Aggregate("", (s, g) => s + g.Count());
    }
    public static string Strings() { var b = new StringBuilder(); for (int i = 0; i < 12; i++) b.Append(i).Append('-').AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "{0:F2}", i / 7.0).Append($"{i:X4}|{(i % 2 == 0 ? "even" : "odd"),6}"); string s = b.ToString(); return s.Replace("even", "E").Split('|').Length + s.Substring(3, 20).ToUpperInvariant() + s.IndexOf("odd", StringComparison.Ordinal) + int.Parse("-123") + string.CompareOrdinal("a", "b"); }
    static async Task<int> Step(int n) { if (n == 0) { await Task.Yield(); return 1; } int a = await Step(n - 1); await Task.Delay(0); return a + n; }
    static async ValueTask<string> Failing() { try { await Task.Run(() => throw new InvalidOperationException("task")); return "no"; } catch (InvalidOperationException e) { await Task.Yield(); return e.Message; } finally { await Task.CompletedTask; } }
    public static string Async() { Task<int>[] all = Enumerable.Range(1, 8).Select(Step).ToArray(); Task.WaitAll(all); var local = new AsyncLocal<int> { Value = 4 }; return string.Join(",", all.Select(t => t.Result)) + Failing().AsTask().Result + Task.Run(() => local.Value).Result; }
    public static long Threads() { long total = 0; object gate = new(); int spin = 0; var t = new Thread[4]; for (int i = 0; i < t.Length; i++) { int id = i; t[i] = new Thread(() => { for (int k = 0; k < 500; k++) { lock (gate) total += k * id; Interlocked.Increment(ref spin); object[] junk = new object[20]; junk[3] = new S40 { R = new S16R { R = junk } }; } }); t[i].Start(); } foreach (Thread x in t) x.Join(); return total * 10000 + spin; }
    public static long Collecting() { long r = 1; var keep = new List<S16R>(); for (int i = 0; i < 300; i++) { S16R x = new S16R { R = new string((char)('a' + i % 26), 10), N = i }; keep.Add(x); if (i % 100 == 0) GC.Collect(i % 3); byte[] junk = new byte[i * 10]; r = H(r, (long)((string)keep[i / 2].R)[3] + junk.Length); } return r; }

    // --- native code -------------------------------------------------------------------------------------------------------------------------
    [UnmanagedFunctionPointer(CallingConvention.Cdecl)] delegate double NativeCall(int a, double b, S8 c, float d, long e, S12 f);
    static double Native(int a, double b, S8 c, float d, long e, S12 f) => a + b * 2 + c.A + c.B * 3 + d * 4 + e * 5 + f.X + f.Y * 6 + f.Z * 7;
    [UnmanagedCallersOnly(CallConvs = new[] { typeof(CallConvCdecl) })] static long FromNative(long a, S16 b, double c) => a + b.A * 2 + b.B * 3 + (long)c;
    static int Managed(int a, S24 b) => a + (int)b.A + b.S.Length;
    public static long FunctionPointers()
    {
        NativeCall n = Native; IntPtr p = Marshal.GetFunctionPointerForDelegate(n); long r = 1; delegate* unmanaged[Cdecl]<long, S16, double, long> f = &FromNative; delegate*<int, S24, int> g = &Managed;
        for (int i = 0; i < 20; i++) { r = H(r, ((delegate* unmanaged[Cdecl]<int, double, S8, float, long, S12, double>)p)(i, 1.5, new S8 { A = 1, B = 2 }, 2.5f, 9, new S12 { X = 1, Y = 2, Z = 3 })); r = H(r, f(i, new S16 { A = 5, B = 6 }, 7.9)); r = H(r, (long)g(i, new S24 { A = 3, S = "four" })); }
        r = H(r, Marshal.GetDelegateForFunctionPointer<NativeCall>(p)(1, 2, new S8 { A = 3, B = 4 }, 5, 6, new S12 { X = 7, Y = 8, Z = 9 })); GC.KeepAlive(n); return r;
    }
    [DllImport("libSystem.Native", EntryPoint = "SystemNative_GetErrNo")] static extern int UnixErrNo();
    [DllImport("kernel32", ExactSpelling = true)] static extern uint GetCurrentThreadId();
    [DllImport("kernel32", ExactSpelling = true, SetLastError = true)] static extern int CloseHandle(IntPtr h);
    [DllImport("kernel32", CharSet = CharSet.Unicode, ExactSpelling = true)] static extern int lstrlenW(string s);
    [DllImport("kernel32", ExactSpelling = true)] static extern int MulDiv(int a, int b, int c);
    public static long PInvokes()
    {
        if (!OperatingSystem.IsWindows()) { UnixErrNo(); return 1; }
        CloseHandle((IntPtr)0x7FFFFFF1); int error = Marshal.GetLastPInvokeError(); return GetCurrentThreadId() != 0 && error == 6 && lstrlenW("text") == 4 && MulDiv(int.MaxValue, 3, 6) == 1073741824 ? 1 : error * 1000 + lstrlenW("text");
    }

    // --- cases that went wrong in earlier versions of the compiler ------------------------------------------------------------------------------
    struct Pair { public int A, B; } struct Shorts { public short A, B, C, D; } struct Trio { public float X, Y, Z; }
    class Box { public int A, B; public object? O; public Pair Two; public S32 Big; public S12 V; public Box? Next; public long Wide; public byte Small; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int Seven() => 7;
    [MethodImpl(MethodImplOptions.NoInlining)] static short Three() => -3;
    [MethodImpl(MethodImplOptions.NoInlining)] static float Half() => 0.5f;
    [MethodImpl(MethodImplOptions.NoInlining)] static byte Tiny() => 200;
    [MethodImpl(MethodImplOptions.NoInlining)] static void Look<T>(ref T x) { }
    [MethodImpl(MethodImplOptions.NoInlining)] static int OfParameter(Pair p) { p.A = Seven(); return p.B * 100 + p.A; }
    [MethodImpl(MethodImplOptions.NoInlining)] static double OfParameter(Trio p) { p.X = Half(); double r = p.Y; p.Y = Half(); return r * 100 + p.Z + p.X; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int OfParameter(Shorts p) { p.A = Three(); p.C = Three(); return p.B * 100 + p.D; }
    /// <summary>The result of a call goes into one field, the fields next to it must stay.</summary>
    public static long Neighbours()
    {
        Pair l; l.A = 1; l.B = 42; Look(ref l); l.A = Seven(); Trio t; t.X = 1; t.Y = 2; t.Z = 3; Look(ref t); t.X = Half(); double y = t.Y; t.Y = Half(); Shorts s = new Shorts { A = 1, B = 2, C = 3, D = 4 }; Look(ref s); s.A = Three(); s.C = Three();
        var b = new Box { B = 9, Two = new Pair { B = 8 } }; b.A = Seven(); b.Two.A = Seven(); b.Small = Tiny(); int[] a = { 1, 2, 3, 4 }; a[1] = Seven(); byte[] c = { 1, 2, 3, 4 }; c[1] = Tiny(); short[] d = { 1, 2, 3, 4 }; d[2] = Three();
        long r = H(H(H(H(H(1, (long)l.B), y), (double)t.Z), (long)(s.B * 10 + s.D)), (long)(b.B * 10 + b.Two.B)); return H(H(H(H(r, (long)a[2]), (long)(c[2] * 10 + c[3])), (long)d[3]), OfParameter(new Pair { A = 1, B = 5 }) + OfParameter(new Trio { X = 1, Y = 2, Z = 3 }) + OfParameter(new Shorts { A = 1, B = 2, C = 3, D = 4 }));
    }
    static Box? NoBox() => null;
    [MethodImpl(MethodImplOptions.NoInlining)] static void Clear(Box b) => b.Big = default;
    [MethodImpl(MethodImplOptions.NoInlining)] static void ClearSmall(Box b) { b.Two = default; b.V = default; }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Copy(Box a, Box b) => a.Big = b.Big;
    [MethodImpl(MethodImplOptions.NoInlining)] static int Chain(Box b) => b.Next!.Next!.B;
    /// <summary>Every one of these is a NullReferenceException.</summary>
    public static string NullAccess()
    {
        Box full = new Box { Next = new Box() }; Box? none = null; string log = "";
        Action[] all = { () => { Box? b = null; _ = b!.B; }, () => { log += NoBox()!.B; }, () => { log += NoBox()!.O; }, () => { NoBox()!.B = 5; }, () => { NoBox()!.O = "x"; }, () => { log += Unsafe.NullRef<int>(); }, () => { NoBox()!.A++; }, () => { NoBox()!.Wide = Seven(); }, () => { log += NoBox()!.Big.C; }, () => Clear(none!), () => ClearSmall(none!), () => Copy(none!, full), () => Copy(full, none!),
            () => Chain(full), () => { log += ((object?)none)!.GetType(); }, () => { log += none!.GetHashCode(); }, () => { log += ((int[]?)null)!.Length; }, () => { log += ((int[]?)null)![1]; }, () => { log += ((string?)null)!.Length; }, () => { ((Action?)null)!(); }, () => { log += (int)(object)none!; }, () => { lock (full) Interlocked.Increment(ref none!.A); }, () => { Interlocked.Exchange(ref none!.O, null); }, () => { log += Volatile.Read(ref none!.B); } };
        for (int i = 0; i < all.Length; i++) { try { all[i](); log += $"[{i} no exception]"; } catch (NullReferenceException) { log += "."; } }
        return log;
    }
    static readonly float[] Numbers = { 0, 0.9f, -0.9f, 1.5f, 127.4f, 200.7f, -5.5f, 254.9f };
    /// <summary>Only values in range, others depend on the processor.</summary>
    public static long SmallCasts() { long r = 1; foreach (float f in Numbers) { r = H(r, (long)(byte)Math.Abs(f)); r = H(r, (long)(sbyte)(f / 2)); r = H(r, (long)(short)(f * 100)); r = H(r, (long)(ushort)Math.Abs(f * 200)); r = H(r, (long)(char)Math.Abs((double)f)); double d = f; r = H(r, (long)(byte)Math.Abs(d) + (sbyte)(d / 2) + (short)d + (ushort)Math.Abs(d)); byte b = 3; b += (byte)Math.Abs(f / 2); r = H(r, (long)b); } return r; }
    class Shared { public long P0, P1, P2, P3, P4, P5, P6, P7, P8, P9; public volatile int Flag; public long Q0, Q1, Q2, Q3, Q4, Q5, Q6, Q7, Q8, Q9; public int Data; public volatile bool Stop; }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Write(Shared s) { for (int i = 1; !s.Stop; i++) { s.Data = i; s.Flag = i; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Read(Shared s, int n) { long bad = 0; for (int i = 0; i < n; i++) { int f = s.Flag; int d = s.Data; if (d < f) bad++; } return bad; }
    /// <summary>Data is written before Flag, a reader that sees the new Flag must see the new Data.</summary>
    public static long Ordering() { var s = new Shared(); var t = new Thread(() => Write(s)); t.Start(); long bad = Read(s, 60000); s.Stop = true; t.Join(); return bad; }

    // Not a check: work whose time shows which compiler was used
    public static long Work(int n) { int[] a = new int[1024]; long r = 0; for (int i = 0; i < n; i++) { int k = (i * 31) & 1023; a[k] += i ^ k; r += a[(k * 7) & 1023] >> 3; } return r; }
}
