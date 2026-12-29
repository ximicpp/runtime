// Vector operations on operands in arrays, for the interpreter. Prints nanoseconds per operation, the best of the rounds. Args: rounds
using System; using System.Diagnostics; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
public static class P {
  const int N = 1024; const MethodImplOptions No = MethodImplOptions.NoInlining;
  static T[] Make<T>(Func<int, T> f) { var a = new T[N]; for (int i = 0; i < N; i++) a[i] = f(i); return a; }
  static readonly Vector2[] a2 = Make(i => new Vector2(i, 1 - i)), b2 = Make(i => new Vector2(3, i)), r2 = new Vector2[N];
  static readonly Vector3[] a3 = Make(i => new Vector3(i, 1, 2)), b3 = Make(i => new Vector3(3, i, 4)), r3 = new Vector3[N];
  static readonly Vector4[] a4 = Make(i => new Vector4(i, 1, 2, 3)), b4 = Make(i => new Vector4(3, i, 4, 5)), r4 = new Vector4[N];
  static readonly Vector64<long>[] l1 = Make(i => Vector64.Create((long)i)), l2 = Make(i => Vector64.Create(500L)), l3 = new Vector64<long>[N];
  static readonly Vector128<int>[] i1 = Make(i => Vector128.Create(i, 2, 3, 4)), i2 = Make(i => Vector128.Create(5, i, 6, 7)), i3 = new Vector128<int>[N];
  static readonly Vector128<float>[] f1 = Make(i => Vector128.Create(i, 2f, 3, 4)), f2 = Make(i => Vector128.Create(5f, i, 6, 7)), f3 = new Vector128<float>[N];
  static readonly Vector256<double>[] d1 = Make(i => Vector256.Create(i, 2.0, 3, 4)), d2 = Make(i => Vector256.Create(5.0, i, 6, 7)), d3 = new Vector256<double>[N];
  static readonly Vector256<byte>[] y1 = Make(i => Vector256.Create((byte)i)), y2 = Make(i => Vector256.Create((byte)77)), y3 = new Vector256<byte>[N];
  static readonly Matrix4x4 m = Matrix4x4.CreateFromYawPitchRoll(1, 2, 3); static readonly float[] s = new float[N];
  [MethodImpl(No)] static void Add2() { for (int i = 0; i < N; i++) r2[i] = a2[i] + b2[i]; }
  [MethodImpl(No)] static void Add3() { for (int i = 0; i < N; i++) r3[i] = a3[i] + b3[i]; }
  [MethodImpl(No)] static void MulAdd3() { for (int i = 0; i < N; i++) r3[i] = a3[i] * 1.5f + b3[i]; }
  [MethodImpl(No)] static void Dot3() { for (int i = 0; i < N; i++) s[i] = Vector3.Dot(a3[i], b3[i]); }
  [MethodImpl(No)] static void Normalize3() { for (int i = 0; i < N; i++) r3[i] = Vector3.Normalize(a3[i]); }
  [MethodImpl(No)] static void Add4() { for (int i = 0; i < N; i++) r4[i] = a4[i] + b4[i]; }
  [MethodImpl(No)] static void MinMax4() { for (int i = 0; i < N; i++) r4[i] = Vector4.Min(a4[i], b4[i]); }
  [MethodImpl(No)] static void Transform4() { for (int i = 0; i < N; i++) r4[i] = Vector4.Transform(a4[i], m); }
  [MethodImpl(No)] static void Min64() { for (int i = 0; i < N; i++) l3[i] = Vector64.Min(l1[i], l2[i]); }
  [MethodImpl(No)] static void AddI() { for (int i = 0; i < N; i++) i3[i] = i1[i] + i2[i]; }
  [MethodImpl(No)] static void MulI() { for (int i = 0; i < N; i++) i3[i] = i1[i] * i2[i]; }
  [MethodImpl(No)] static void SelectI() { for (int i = 0; i < N; i++) i3[i] = Vector128.ConditionalSelect(Vector128.GreaterThan(i1[i], i2[i]), i1[i], i2[i]); }
  [MethodImpl(No)] static void ShiftI() { for (int i = 0; i < N; i++) i3[i] = i1[i] << 3; }
  [MethodImpl(No)] static void SumI() { for (int i = 0; i < N; i++) s[i] = Vector128.Sum(i1[i]); }
  [MethodImpl(No)] static void MulF() { for (int i = 0; i < N; i++) f3[i] = f1[i] * f2[i]; }
  [MethodImpl(No)] static void MinF() { for (int i = 0; i < N; i++) f3[i] = Vector128.Min(f1[i], f2[i]); }
  [MethodImpl(No)] static void AddD() { for (int i = 0; i < N; i++) d3[i] = d1[i] + d2[i]; }
  [MethodImpl(No)] static void MaxB() { for (int i = 0; i < N; i++) y3[i] = Vector256.Max(y1[i], y2[i]); }
  static int Main(string[] args) {
    int rounds = args.Length > 0 ? int.Parse(args[0]) : 200;
    foreach (Action f in new Action[] { Add2, Add3, MulAdd3, Dot3, Normalize3, Add4, MinMax4, Transform4, Min64, AddI, MulI, SelectI, ShiftI, SumI, MulF, MinF, AddD, MaxB }) {
      for (int k = 0; k < 50; k++) f();
      double best = double.MaxValue; for (int k = 0; k < rounds; k++) { long t = Stopwatch.GetTimestamp(); for (int j = 0; j < 10; j++) f(); best = Math.Min(best, Stopwatch.GetElapsedTime(t).TotalNanoseconds / (10 * N)); }
      Console.WriteLine($"{f.Method.Name} {best:F3}"); }
    return 100; } }
