// One thread changes one float of a quaternion between two values, the other rotates vectors by it. Each result must belong to one of the two values,
// because the element is read once. Args: seconds
using System; using System.Diagnostics; using System.Numerics; using System.Runtime.CompilerServices; using System.Threading;
public static class P {
  static Quaternion[] q = { new(0.5f, 0.25f, -0.5f, 0.75f) }; static volatile bool stop;
  [MethodImpl(MethodImplOptions.NoInlining)] static Vector3 R3(Quaternion[] a, Vector3 v) => Vector3.Transform(v, a[0]);
  [MethodImpl(MethodImplOptions.NoInlining)] static Vector4 R4(Quaternion[] a, Vector4 v) => Vector4.Transform(v, a[0]);
  [MethodImpl(MethodImplOptions.NoInlining)] static Vector2 R2(Quaternion[] a, Vector2 v) => Vector2.Transform(v, a[0]);
  static int Main(string[] args) {
    var v = new Vector3(1, 2, 3); var v4 = new Vector4(1, 2, 3, 1); var v2 = new Vector2(1, 2); var w = new Vector3[2]; var w4 = new Vector4[2]; var w2 = new Vector2[2];
    for (int k = 0; k < 200; k++) for (int i = 0; i < 2; i++) { q[0].X = i == 0 ? 0.5f : 2f; w[i] = R3(q, v); w4[i] = R4(q, v4); w2[i] = R2(q, v2); }
    var t = new Thread(() => { ref float x = ref q[0].X; while (!stop) { Volatile.Write(ref x, 0.5f); Volatile.Write(ref x, 2f); } }); t.Start();
    long n = 0, bad3 = 0, bad4 = 0, bad2 = 0; var s = Stopwatch.StartNew(); long ms = args.Length > 0 ? int.Parse(args[0]) * 1000 : 3000;
    while (s.ElapsedMilliseconds < ms) for (int i = 0; i < 1000; i++) { n++; var r = R3(q, v); if (r != w[0] && r != w[1]) bad3++; var r4 = R4(q, v4); if (r4 != w4[0] && r4 != w4[1]) bad4++; var r2 = R2(q, v2); if (r2 != w2[0] && r2 != w2[1]) bad2++; }
    stop = true; t.Join(); Console.WriteLine($"{n} rounds, results that belong to no value: Vector3 {bad3}, Vector4 {bad4}, Vector2 {bad2}"); return bad3 + bad4 + bad2 == 0 ? 100 : 101; } }
