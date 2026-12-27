// Compiled part of So2
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
[StructLayout(LayoutKind.Sequential, Size = 24000)] public struct Huge { public long A; public object O; } public struct Mid { public long A, B, C, D, E, F, G, H; public object O; }
public delegate int DH(int n, Huge h); public delegate int DM(int n, Mid m); public delegate int DO(IT t, int n);
public interface IT { int Go(int n); }
public static class Lib { [MethodImpl(MethodImplOptions.NoInlining)] public static int CallH(DH d, int n, Huge h) { h.A++; return d(n, h) + 1; } [MethodImpl(MethodImplOptions.NoInlining)] public static int CallM(DM d, int n, Mid m) { m.H++; return d(n, m) + 1; } [MethodImpl(MethodImplOptions.NoInlining)] public static int Call(Func<int, int> d, int n) => d(n) + 1; }
