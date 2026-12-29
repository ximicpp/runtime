using System; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.Intrinsics;
static class P {
  [MethodImpl(MethodImplOptions.NoInlining)] static void Copy(ref Vector<int> d, ref Vector<int> s) { Vector<int> t = s; Use(ref t); d = t; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void Copy2(ref Vector<int> d, ref Vector<int> s) { Vector<int> t = s; d = t; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void Swap(ref Vector<int> d, ref Vector<int> s) { Vector<int> t = s; s = d; d = t; }
  [MethodImpl(MethodImplOptions.NoInlining)] static void Use(ref Vector<int> t) { }
  [MethodImpl(MethodImplOptions.NoInlining)] static Vector128<byte> Sh(Vector128<byte> v, Vector128<byte> i) => Vector128.ShuffleNative(v, i);
  static int Main() {
    var a = new int[Vector<int>.Count]; for (int i = 0; i < a.Length; i++) a[i] = i + 1; var v = new Vector<int>(a);
    Vector<int> d = default; Copy(ref d, ref v); Console.WriteLine(d); d = default; Copy2(ref d, ref v); Console.WriteLine(d); d = default; Swap(ref d, ref v); Console.WriteLine(d + " " + v);
    var x = Vector128.Create((byte)1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15, 16); var idx = Vector128.Create((byte)17, 200, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 16, 127);
    Func<Vector128<byte>, Vector128<byte>, Vector128<byte>> f = Vector128.ShuffleNative; Console.WriteLine(Sh(x, idx)); Console.WriteLine(f(x, idx)); Console.WriteLine(Sh(x, idx) == f(x, idx));
    return 100; } }
