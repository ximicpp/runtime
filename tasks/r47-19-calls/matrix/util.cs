using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
public static unsafe class U {
  public struct P<T> { public byte A; public T V; public byte Z; }
  public class Box<T> { public static Box<T> I = new(); public T V; public ulong Z; }
  public static byte[] Buf = new byte[256]; public static byte* Mem = (byte*)NativeMemory.AlignedAlloc(256, 64);
  static int only = -1, reps;
  public struct H { public ulong X; public bool Show;
    public void Mix(ulong v) { X = (X ^ v) * 0x9E3779B97F4A7C15; X ^= X >> 29; }
    [MethodImpl(MethodImplOptions.NoInlining)] public void Add<T>(T v) where T : unmanaged {
      byte* p = (byte*)&v; int s = sizeof(T); for (int i = 0; i < s; i++) Mix(p[i] + 1ul);
      if (Show) { Console.Write("  "); for (int i = 0; i < s; i++) Console.Write(p[i].ToString("X2") + ((i & 7) == 7 ? " " : "")); Console.WriteLine(); } } }
  static readonly double[] D = { 0.0, -0.0, 1, -1, double.NaN, double.PositiveInfinity, double.NegativeInfinity, 1.5, -2.5, 0.5, 2.5, 3e9, -3e9, 2147483648.0, 9.3e18, -9.3e18, 1.9e19, 5e-324, 1e-40, 1e308, 3.4e38, -127.7, 255.9, 4294967295.0, 16777217, 0.1, 0.2, 1e10, 1.0000001, -7 };
  static readonly long[] L = { 0, 1, -1, long.MinValue, long.MaxValue, int.MinValue, int.MaxValue, 127, 128, -128, 255, 32767, -32768, 65535, 3, -5, unchecked((long)0x8000000000000001), 0x123456789ABCDEF0, 7, 0x5555555555555555, 4294967295, 2, 100, -100, 16777217 };
  static T El<T>(int i) where T : unmanaged {
    T r = default; if (typeof(T) == typeof(float)) { *(float*)&r = (float)D[i % D.Length]; if (i % 97 == 41) *(uint*)&r = 0xFFC12345; } else if (typeof(T) == typeof(double)) { *(double*)&r = D[i % D.Length]; if (i % 97 == 41) *(ulong*)&r = 0x7FF8000000012345; } else { long v = L[i % L.Length]; if (i % 3 == 1) v ^= i * 0x01010101; *(T*)&r = *(T*)&v; }
    return r; }
  public static T S<T>(int k, int i) where T : unmanaged => typeof(T) == typeof(nuint) || (typeof(T) == typeof(int) && i > 0) ? Cast<T>(typeof(T) == typeof(nuint) ? (k & 3) : new[] { 0, 1, 3, 7, 8, 15, 16, 31, 32, 33, 63, 64, -1, 5 }[k % 14]) : El<T>(k * 5 + i * 3);
  static T Cast<T>(long v) where T : unmanaged => *(T*)&v;
  [MethodImpl(MethodImplOptions.NoInlining)] public static TV V<TV, T>(int k, int i) where TV : unmanaged where T : unmanaged {
    TV v = default; T* p = (T*)&v; int c = sizeof(TV) / sizeof(T); int m = k % 6; if (m == 1) i = 0;
    for (int j = 0; j < c; j++) p[j] = m == 2 ? El<T>(k + i) : m == 3 && j > 0 ? El<T>(k + 2 + i * j) : El<T>(k * 7 + i * 11 + j * (1 + k % 5));
    if (m == 4 && i > 0) { p[c - 1] = El<T>(k); } return v; }
  public static void Init(int k) { for (int i = 0; i < 256; i++) { Buf[i] = (byte)(i * 37 + k); Mem[i] = (byte)(i * 41 + k); } }
  public static void Done(ref H h) { for (int i = 0; i < 256; i++) { h.Mix(Buf[i]); h.Mix(Mem[i]); } }
  public static void Run(int id, delegate*<ref H, int, void> f) { if (only >= 0 && id != only) return; H h = default;
    for (int k = 0; k < reps; k++) { h.Show = only >= 0; if (h.Show) Console.WriteLine($"k {k}"); try { f(ref h, k); } catch (Exception e) when (e is not NullReferenceException) { string n = e.GetType().Name; foreach (char c in n) h.Mix(c); if (h.Show) Console.WriteLine("  " + n); } } Console.WriteLine($"{id} {h.X:X}"); }
  static int Main(string[] a) { reps = int.Parse(a[0]); if (a.Length > 1) only = int.Parse(a[1]); R.All(); Console.WriteLine("end"); return 100; } }
