using System; using System.Numerics; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
static class T {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  static string B(double d) => BitConverter.DoubleToInt64Bits(d).ToString("X16"); static string B(float d) => BitConverter.SingleToInt32Bits(d).ToString("X8");
  // each: a direct call in a plain method against a delegate to the function itself
  [MethodImpl(N)] static double D1(double x) => double.ReciprocalEstimate(x);
  [MethodImpl(N)] static double D2(double x) => double.ReciprocalSqrtEstimate(x);
  [MethodImpl(N)] static float F1(float x) => float.ReciprocalEstimate(x);
  [MethodImpl(N)] static float F2(float x) => float.ReciprocalSqrtEstimate(x);
  [MethodImpl(N)] static double Fma(double a, double b, double c) => double.MultiplyAddEstimate(a, b, c);
  [MethodImpl(N)] static double Max(double a, double b) => double.MaxNative(a, b);
  [MethodImpl(N)] static double Min(double a, double b) => double.MinNative(a, b);
  [MethodImpl(N)] static int Ci(double a) => double.ConvertToIntegerNative<int>(a);
  [MethodImpl(N)] static ulong Cu(float a) => float.ConvertToIntegerNative<ulong>(a);
  [MethodImpl(N)] static double Lerp(double a, double b, double c) => double.Lerp(a, b, c);
  [MethodImpl(N)] static Vector4 V4Max(Vector4 a, Vector4 b) => Vector4.MaxNative(a, b);
  [MethodImpl(N)] static Vector4 V4Min(Vector4 a, Vector4 b) => Vector4.MinNative(a, b);
  [MethodImpl(N)] static Vector4 V4Fma(Vector4 a, Vector4 b, Vector4 c) => Vector4.MultiplyAddEstimate(a, b, c);
  [MethodImpl(N)] static float V4Dot(Vector4 a, Vector4 b) => Vector4.Dot(a, b);
  [MethodImpl(N)] static float V3Dot(Vector3 a, Vector3 b) => Vector3.Dot(a, b);
  [MethodImpl(N)] static float V3Len(Vector3 a) => a.Length();
  [MethodImpl(N)] static Vector3 V3Norm(Vector3 a) => Vector3.Normalize(a);
  [MethodImpl(N)] static Vector128<int> VCi(Vector128<float> a) => Vector128.ConvertToInt32Native(a);
  [MethodImpl(N)] static Vector128<int> VSh(Vector128<int> a, Vector128<int> b) => Vector128.ShuffleNative(a, b);
  [MethodImpl(N)] static Vector128<float> VMax(Vector128<float> a, Vector128<float> b) => Vector128.MaxNative(a, b);
  [MethodImpl(N)] static float VSum(Vector128<float> a) => Vector128.Sum(a);
  [MethodImpl(N)] static Quaternion QMul(Quaternion a, Quaternion b) => a * b;
  static void C(string n, object a, object b) => Console.WriteLine($"{n,-10} {a} {(a.Equals(b) ? "same" : "DIFFERENT " + b)}");
  static string S(Vector4 v) => B(v.X)+B(v.Y)+B(v.Z)+B(v.W); static string S(Vector3 v) => B(v.X)+B(v.Y)+B(v.Z); static string S(Vector128<float> v) => S(v.AsVector4());
  static void Main() { System.Environment.ExitCode = 100; 
    Func<double,double> d1 = double.ReciprocalEstimate, d2 = double.ReciprocalSqrtEstimate; Func<float,float> f1 = float.ReciprocalEstimate, f2 = float.ReciprocalSqrtEstimate;
    Func<double,double,double,double> fma = double.MultiplyAddEstimate, lerp = double.Lerp; Func<double,double,double> mx = double.MaxNative, mn = double.MinNative; Func<double,int> ci = double.ConvertToIntegerNative<int>; Func<float,ulong> cu = float.ConvertToIntegerNative<ulong>;
    C("rcp", B(D1(5)), B(d1(5))); C("rsqrt", B(D2(5)), B(d2(5))); C("rcpf", B(F1(5)), B(f1(5))); C("rsqrtf", B(F2(5)), B(f2(5)));
    double a = 1 + Math.Pow(2, -30), b = 1 - Math.Pow(2, -30); C("fma", B(Fma(a, b, -1)), B(fma(a, b, -1))); C("lerp", B(Lerp(a, 3.3, 0.1)), B(lerp(a, 3.3, 0.1)));
    C("max", B(Max(double.NaN, 1)), B(mx(double.NaN, 1))); C("max2", B(Max(1, double.NaN)), B(mx(1, double.NaN))); C("min", B(Min(-0.0, 0.0)), B(mn(-0.0, 0.0)));
    C("ci", Ci(double.MaxValue), ci(double.MaxValue)); C("cu", Cu(-1f), cu(-1f));
    var p = new Vector4(float.NaN, 1, -0f, 3.3333333f); var q = new Vector4(1, float.NaN, 0f, 1.7f); var r = new Vector4(1.1f, 2.2f, 3.3f, 4.4f); var s = new Vector4(5.5f, 6.61f, 7.7f, 8.83f);
    Func<Vector4,Vector4,Vector4> v4max = Vector4.MaxNative, v4min = Vector4.MinNative; Func<Vector4,Vector4,Vector4,Vector4> v4fma = Vector4.MultiplyAddEstimate; Func<Vector4,Vector4,float> v4dot = Vector4.Dot; Func<Vector3,Vector3,float> v3dot = Vector3.Dot; Func<Vector3,Vector3> v3n = Vector3.Normalize;
    C("v4max", S(V4Max(p, q)), S(v4max(p, q))); C("v4min", S(V4Min(p, q)), S(v4min(p, q))); C("v4fma", S(V4Fma(r, s, -r * s)), S(v4fma(r, s, -r * s))); C("v4dot", B(V4Dot(r, s)), B(v4dot(r, s)));
    var r3 = new Vector3(1.1f, 2.2f, 3.3f); var s3 = new Vector3(5.5f, 6.61f, 7.7f); C("v3dot", B(V3Dot(r3, s3)), B(v3dot(r3, s3))); C("v3norm", S(V3Norm(r3)), S(v3n(r3))); Console.WriteLine("v3len " + B(V3Len(r3)));
    Func<Vector128<float>,Vector128<int>> vci = Vector128.ConvertToInt32Native; Func<Vector128<int>,Vector128<int>,Vector128<int>> vsh = Vector128.ShuffleNative; Func<Vector128<float>,Vector128<float>,Vector128<float>> vmax = Vector128.MaxNative; Func<Vector128<float>,float> vsum = Vector128.Sum;
    var big = Vector128.Create(float.MaxValue, -5e10f, float.NaN, 2.5f); C("vci", VCi(big), vci(big)); var ix = Vector128.Create(5, -1, 3, 100); var iv = Vector128.Create(10, 11, 12, 13); C("vsh", VSh(iv, ix), vsh(iv, ix)); C("vmax", S(VMax(p.AsVector128(), q.AsVector128())), S(vmax(p.AsVector128(), q.AsVector128()))); C("vsum", B(VSum(r.AsVector128())), B(vsum(r.AsVector128())));
    Func<Quaternion,Quaternion,Quaternion> qm = Quaternion.Multiply; var q1 = new Quaternion(1.1f,2.2f,3.3f,4.4f); var q2 = new Quaternion(0.3f,0.7f,0.11f,0.13f); C("quat", S(QMul(q1,q2).AsVector4()), S(qm(q1,q2).AsVector4()));
  }
}
