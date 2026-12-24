// Loads InterpCheckLibrary.dll from memory, so that it has no precompiled code, and calls every check in it many times.
// InterpCheck.dll run <library> <file> [name]  writes the values of all checks or of one, exit code 100 when every check always returned the same value
// InterpCheck.dll time <library>               prints how long a fixed amount of work takes
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Numerics;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.Loader;
using System.Threading;

class Host : IHost // compiled code that the interpreted code calls
{
    public S1 M1(S1 a) => new S1 { A = (byte)(a.A + 1) };
    public S2 M2(S2 a, S1 b) => new S2 { A = (short)(a.A * b.A) };
    public S3 M3(int x, S3 a) => new S3 { A = (byte)(a.C - x), B = a.A, C = a.B };
    public S4 M4(S4 a, double d) => new S4 { A = (float)(a.A * d) };
    public S5 M5(S5 a) => new S5 { A = a.E, B = a.D, C = a.C, D = a.B, E = a.A };
    public S8 M8(S8 a, S8F b) => new S8 { A = a.B + (int)b.B, B = a.A };
    public S8F M8F(S8F a, int i) => new S8F { A = a.B * i, B = a.A };
    public S8D M8D(S8D a, float f) => new S8D { A = a.A / f };
    public S12 M12(S12 a, S12 b) => new S12 { X = a.X * b.Z, Y = a.Y - b.Y, Z = a.Z + b.X };
    public S16 M16(long x, S16 a) => new S16 { A = a.B * x, B = a.A };
    public S16D M16D(S16D a, S4 f) => new S16D { A = a.B * f.A, B = a.A };
    public S16R M16R(S16R a) => new S16R { R = a.R + "!", N = a.N * 2 };
    public S24 M24(S24 a, S1 b) { GC.Collect(0); return new S24 { A = a.A + b.A, S = a.S + a.S, D = -a.D }; }
    public S32 M32(S32 a, S32 b, float f) => new S32 { A = a.A * b.D, B = a.B + f, C = a.C - b.C, D = a.D / b.A };
    public S40 M40(S40 a) => new S40 { R = new S16R { R = a.T.S, N = a.R.N }, T = new S24 { A = a.T.A, S = (string)a.R.R, D = a.T.D * 2 } };
    public double Mix(byte a, short b, int c, long d, float e, double f, sbyte g, ushort h, uint i, ulong j, bool k, char l, E8 m, E64 n) => a + b * 2.0 + c * 3 + d * 4 + e * 5 + f * 6 + g * 7 + h * 8 + i * 9.0 + (j == ulong.MaxValue ? 10 : 0) + (k ? 11 : 0) + l * 12 + (int)m * 13 + (n == E64.B ? 14 : 0);
    public ref int Ref(int[] a, int i) => ref a[i];
    public T Echo<T>(T value) => value;
    public T[] Fill<T>(T value, int n) { T[] a = new T[n]; Array.Fill(a, value); return a; }
    public S24 Callback(StructCall f, int n) { S24 sum = default; for (int i = 0; i < n; i++) { S24 x = f(new S3 { A = (byte)i, B = 7 }, i * 0.5f, new S16D { A = i, B = 2 }, i * 1000L, new S5 { E = 9 }, i / 4.0, new S32 { D = i }, (byte)(255 - i)); sum.A += x.A; sum.S += x.S.Length + ","; sum.D += x.D; } return sum; }
    public int Throw(int n) => n == 0 ? throw new ArgumentException("compiled") : Throw(n - 1) + 1;
    public long Sum(ReadOnlySpan<int> s) { long r = 0; foreach (int x in s) r = r * 3 + x; return r; }
    public Vector128Pair V(Vector2 a, Vector3 b, Vector4 c) => new Vector128Pair { A = c * a.X + new Vector4(b, a.Y), B = b * a.Y };
    public StructCall Compiled => (a, b, c, d, e, f, g, h) => new S24 { A = a.A * 2 + d + h, S = "host" + b, D = c.B + f * g.D };
}

static class Program
{
    static int Main(string[] args)
    {
        AssemblyLoadContext.Default.LoadFromStream(new MemoryStream(File.ReadAllBytes(args[1])));
        return args[0] == "time" ? Time() : Run(args[2], args.Length > 3 ? args[3] : "");
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Time()
    {
        Checks.Work(1000);
        for (int i = 0; i < 200; i++) Checks.Work(100); // enough calls for the version that is compiled in two steps
        Thread.Sleep(300);
        double best = double.MaxValue;
        for (int i = 0; i < 5; i++) { long t = Stopwatch.GetTimestamp(); Checks.Work(2_000_000); best = Math.Min(best, Stopwatch.GetElapsedTime(t).TotalMilliseconds); }
        Console.WriteLine(FormattableString.Invariant($"work {best:F2} ms"));
        return 100;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Run(string file, string only)
    {
        Bridge.Host = new Host();
        var checks = new List<(string Name, Func<string> Call)>();
        foreach (MethodInfo m in typeof(Checks).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
        {
            if (m.GetParameters().Length != 0 || (only != "" && m.Name != only)) continue;
            if (m.ReturnType == typeof(string)) { var f = m.CreateDelegate<Func<string>>(); checks.Add((m.Name, () => f())); }
            else if (m.ReturnType == typeof(long)) { var f = m.CreateDelegate<Func<long>>(); checks.Add((m.Name, () => f().ToString())); }
        }
        checks.Sort((a, b) => string.CompareOrdinal(a.Name, b.Name));
        var first = new Dictionary<string, string>();
        int bad = 0;
        for (int round = 0; round < 45; round++)
        {
            if (round == 35) Thread.Sleep(500); // the methods that ran 30 times are optimized in the background, the later rounds use the new code
            foreach (var (name, call) in checks)
            {
                string value;
                try { value = call(); }
                catch (Exception e) { value = "EXCEPTION " + e.ToString().ReplaceLineEndings(" "); }
                if (first.TryAdd(name, value)) continue;
                if (value != first[name] && bad++ < 20) Console.WriteLine($"{name} changed in round {round}: {first[name]} -> {value}");
            }
        }
        using (var w = new StreamWriter(file)) foreach (var (name, _) in checks) w.WriteLine($"{name}\t{first[name]}");
        Console.WriteLine($"{checks.Count} checks, {bad} values changed");
        return bad == 0 ? 100 : 1;
    }
}
