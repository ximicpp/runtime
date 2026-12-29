using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
class P {
  // Results of async methods that were suspended, of every primitive size
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<long> L(long x) { await Task.Yield(); return x * 0x1_0000_0001; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<ulong> U(ulong x) { await Task.Yield(); return ~x; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<double> D(double x) { await Task.Yield(); return x / 3; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<nint> N(nint x) { await Task.Yield(); return x << 33; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<sbyte> B(int x) { await Task.Yield(); return (sbyte)x; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<ushort> S(int x) { await Task.Yield(); return (ushort)x; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<float> F(float x) { await Task.Yield(); return x / 7; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async ValueTask<long> V(long x) { await Task.Yield(); return x - long.MaxValue; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<bool> Z(int x) { await Task.Yield(); return (x & 256) != 0; }
  [MethodImpl(MethodImplOptions.NoInlining)] static async Task<string> All(int i) { long a = await L(i + 5); ulong b = await U((ulong)i); double c = await D(i + 1); nint d = await N(i + 3); sbyte e = await B(i * 77); ushort f = await S(-i); float g = await F(i + 2); long h = await V(i); bool z = await Z(i * 99); return $"{a} {b} {c:R} {d} {(int)e} {(int)f} {g:R} {h} {z}"; }
  static string Expected(int i) => $"{(i + 5) * 0x1_0000_0001L} {~(ulong)i} {(double)(i + 1) / 3:R} {(nint)(i + 3) << 33} {(int)(sbyte)(i * 77)} {(int)(ushort)-i} {(float)(i + 2) / 7:R} {i - long.MaxValue} {(i * 99 & 256) != 0}";
  static int Main() { int bad = 0; var sw=System.Diagnostics.Stopwatch.StartNew(); Console.WriteLine($"start {GC.CollectionCount(0)}"); for (int i = 0; i < 100; i++) { if (i%10==0) Console.WriteLine($"{i} {sw.ElapsedMilliseconds} ms gcs {GC.CollectionCount(0)} threads {System.Threading.ThreadPool.ThreadCount}"); string g = All(i).GetAwaiter().GetResult(), e = Expected(i); if (g != e && bad++ < 2) Console.WriteLine($"{i}: {g}\n expected {e}"); } Console.WriteLine(bad + " wrong"); return bad == 0 ? 100 : 101; } }
