using System; using System.Buffers.Binary; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics;
unsafe static class S { public static int a; public static long b; public static int c; public static ReadOnlySpan<byte> Data => new byte[] { 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13 }; public static int F(int x) => x + 1; }
static class T { public static long x; }
unsafe static class Fold {
[MethodImpl(MethodImplOptions.NoInlining)] static nint Hide(nint p) => p;
static int bad, count; static void Check(string n, double g, double r) { count++; if (!g.Equals(r)) { bad++; Console.WriteLine($"{n}: {g} instead of {r}"); } }
static void Check(string n, long g, long r) { count++; if (g != r) { bad++; Console.WriteLine($"{n}: {g:x} instead of {r:x}"); } }
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O0(long p) => (long)((int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R0(long p) => (long)((int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D0_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I0_fieldA() => O0((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D0_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I0_fieldC() => O0((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D0_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I0_data() => O0((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D0_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I0_func() => O0((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D0_type() { long p = typeof(S).TypeHandle.Value; return (long)((int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I0_type() => O0(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D0_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I0_other() => O0((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O1(long p) => (long)((uint)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R1(long p) => (long)((uint)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D1_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I1_fieldA() => O1((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D1_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I1_fieldC() => O1((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D1_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I1_data() => O1((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D1_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I1_func() => O1((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D1_type() { long p = typeof(S).TypeHandle.Value; return (long)((uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I1_type() => O1(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D1_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I1_other() => O1((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O2(long p) => (long)((short)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R2(long p) => (long)((short)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D2_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((short)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I2_fieldA() => O2((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D2_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((short)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I2_fieldC() => O2((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D2_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((short)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I2_data() => O2((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D2_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((short)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I2_func() => O2((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D2_type() { long p = typeof(S).TypeHandle.Value; return (long)((short)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I2_type() => O2(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D2_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((short)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I2_other() => O2((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O3(long p) => (long)((ushort)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R3(long p) => (long)((ushort)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D3_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((ushort)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I3_fieldA() => O3((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D3_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((ushort)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I3_fieldC() => O3((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D3_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((ushort)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I3_data() => O3((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D3_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((ushort)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I3_func() => O3((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D3_type() { long p = typeof(S).TypeHandle.Value; return (long)((ushort)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I3_type() => O3(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D3_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((ushort)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I3_other() => O3((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O4(long p) => (long)((byte)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R4(long p) => (long)((byte)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D4_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((byte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I4_fieldA() => O4((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D4_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((byte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I4_fieldC() => O4((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D4_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((byte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I4_data() => O4((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D4_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((byte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I4_func() => O4((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D4_type() { long p = typeof(S).TypeHandle.Value; return (long)((byte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I4_type() => O4(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D4_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((byte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I4_other() => O4((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O5(long p) => (long)((sbyte)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R5(long p) => (long)((sbyte)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D5_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((sbyte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I5_fieldA() => O5((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D5_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((sbyte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I5_fieldC() => O5((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D5_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((sbyte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I5_data() => O5((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D5_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((sbyte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I5_func() => O5((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D5_type() { long p = typeof(S).TypeHandle.Value; return (long)((sbyte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I5_type() => O5(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D5_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((sbyte)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I5_other() => O5((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O6(long p) => (long)((ulong)(uint)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R6(long p) => (long)((ulong)(uint)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D6_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((ulong)(uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I6_fieldA() => O6((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D6_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((ulong)(uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I6_fieldC() => O6((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D6_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((ulong)(uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I6_data() => O6((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D6_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((ulong)(uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I6_func() => O6((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D6_type() { long p = typeof(S).TypeHandle.Value; return (long)((ulong)(uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I6_type() => O6(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D6_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((ulong)(uint)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I6_other() => O6((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O7(long p) => (long)((long)(int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R7(long p) => (long)((long)(int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D7_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I7_fieldA() => O7((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D7_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I7_fieldC() => O7((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D7_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I7_data() => O7((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D7_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I7_func() => O7((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D7_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I7_type() => O7(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D7_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I7_other() => O7((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O8(long p) => (long)(-p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R8(long p) => (long)(-p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D8_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(-p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I8_fieldA() => O8((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D8_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(-p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I8_fieldC() => O8((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D8_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(-p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I8_data() => O8((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D8_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(-p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I8_func() => O8((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D8_type() { long p = typeof(S).TypeHandle.Value; return (long)(-p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I8_type() => O8(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D8_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(-p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I8_other() => O8((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O9(long p) => (long)(~p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R9(long p) => (long)(~p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D9_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(~p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I9_fieldA() => O9((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D9_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(~p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I9_fieldC() => O9((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D9_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(~p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I9_data() => O9((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D9_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(~p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I9_func() => O9((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D9_type() { long p = typeof(S).TypeHandle.Value; return (long)(~p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I9_type() => O9(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D9_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(~p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I9_other() => O9((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O10(long p) => (long)(p >> 3);
[MethodImpl(MethodImplOptions.NoInlining)] static long R10(long p) => (long)(p >> 3);
[MethodImpl(MethodImplOptions.NoInlining)] static long D10_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p >> 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I10_fieldA() => O10((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D10_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p >> 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I10_fieldC() => O10((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D10_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p >> 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I10_data() => O10((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D10_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p >> 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I10_func() => O10((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D10_type() { long p = typeof(S).TypeHandle.Value; return (long)(p >> 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I10_type() => O10(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D10_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p >> 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I10_other() => O10((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O11(long p) => (long)((long)((ulong)p >> 32));
[MethodImpl(MethodImplOptions.NoInlining)] static long R11(long p) => (long)((long)((ulong)p >> 32));
[MethodImpl(MethodImplOptions.NoInlining)] static long D11_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)((ulong)p >> 32)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I11_fieldA() => O11((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D11_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)((ulong)p >> 32)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I11_fieldC() => O11((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D11_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)((ulong)p >> 32)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I11_data() => O11((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D11_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)((ulong)p >> 32)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I11_func() => O11((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D11_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)((ulong)p >> 32)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I11_type() => O11(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D11_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)((ulong)p >> 32)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I11_other() => O11((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O12(long p) => (long)(p << 5);
[MethodImpl(MethodImplOptions.NoInlining)] static long R12(long p) => (long)(p << 5);
[MethodImpl(MethodImplOptions.NoInlining)] static long D12_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p << 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I12_fieldA() => O12((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D12_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p << 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I12_fieldC() => O12((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D12_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p << 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I12_data() => O12((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D12_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p << 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I12_func() => O12((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D12_type() { long p = typeof(S).TypeHandle.Value; return (long)(p << 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I12_type() => O12(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D12_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p << 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I12_other() => O12((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O13(long p) => (long)(p & 7);
[MethodImpl(MethodImplOptions.NoInlining)] static long R13(long p) => (long)(p & 7);
[MethodImpl(MethodImplOptions.NoInlining)] static long D13_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p & 7); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I13_fieldA() => O13((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D13_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p & 7); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I13_fieldC() => O13((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D13_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p & 7); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I13_data() => O13((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D13_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p & 7); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I13_func() => O13((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D13_type() { long p = typeof(S).TypeHandle.Value; return (long)(p & 7); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I13_type() => O13(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D13_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p & 7); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I13_other() => O13((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O14(long p) => (long)(p & 0xFFF);
[MethodImpl(MethodImplOptions.NoInlining)] static long R14(long p) => (long)(p & 0xFFF);
[MethodImpl(MethodImplOptions.NoInlining)] static long D14_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p & 0xFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I14_fieldA() => O14((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D14_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p & 0xFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I14_fieldC() => O14((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D14_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p & 0xFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I14_data() => O14((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D14_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p & 0xFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I14_func() => O14((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D14_type() { long p = typeof(S).TypeHandle.Value; return (long)(p & 0xFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I14_type() => O14(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D14_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p & 0xFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I14_other() => O14((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O15(long p) => (long)(p & ~15L);
[MethodImpl(MethodImplOptions.NoInlining)] static long R15(long p) => (long)(p & ~15L);
[MethodImpl(MethodImplOptions.NoInlining)] static long D15_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p & ~15L); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I15_fieldA() => O15((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D15_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p & ~15L); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I15_fieldC() => O15((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D15_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p & ~15L); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I15_data() => O15((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D15_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p & ~15L); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I15_func() => O15((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D15_type() { long p = typeof(S).TypeHandle.Value; return (long)(p & ~15L); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I15_type() => O15(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D15_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p & ~15L); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I15_other() => O15((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O16(long p) => (long)(p | 1);
[MethodImpl(MethodImplOptions.NoInlining)] static long R16(long p) => (long)(p | 1);
[MethodImpl(MethodImplOptions.NoInlining)] static long D16_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p | 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I16_fieldA() => O16((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D16_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p | 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I16_fieldC() => O16((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D16_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p | 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I16_data() => O16((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D16_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p | 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I16_func() => O16((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D16_type() { long p = typeof(S).TypeHandle.Value; return (long)(p | 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I16_type() => O16(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D16_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p | 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I16_other() => O16((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O17(long p) => (long)(p ^ 0x55);
[MethodImpl(MethodImplOptions.NoInlining)] static long R17(long p) => (long)(p ^ 0x55);
[MethodImpl(MethodImplOptions.NoInlining)] static long D17_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p ^ 0x55); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I17_fieldA() => O17((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D17_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p ^ 0x55); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I17_fieldC() => O17((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D17_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p ^ 0x55); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I17_data() => O17((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D17_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p ^ 0x55); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I17_func() => O17((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D17_type() { long p = typeof(S).TypeHandle.Value; return (long)(p ^ 0x55); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I17_type() => O17(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D17_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p ^ 0x55); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I17_other() => O17((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O18(long p) => (long)(p * 3);
[MethodImpl(MethodImplOptions.NoInlining)] static long R18(long p) => (long)(p * 3);
[MethodImpl(MethodImplOptions.NoInlining)] static long D18_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p * 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I18_fieldA() => O18((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D18_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p * 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I18_fieldC() => O18((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D18_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p * 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I18_data() => O18((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D18_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p * 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I18_func() => O18((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D18_type() { long p = typeof(S).TypeHandle.Value; return (long)(p * 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I18_type() => O18(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D18_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p * 3); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I18_other() => O18((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O19(long p) => (long)(p / 16);
[MethodImpl(MethodImplOptions.NoInlining)] static long R19(long p) => (long)(p / 16);
[MethodImpl(MethodImplOptions.NoInlining)] static long D19_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p / 16); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I19_fieldA() => O19((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D19_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p / 16); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I19_fieldC() => O19((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D19_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p / 16); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I19_data() => O19((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D19_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p / 16); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I19_func() => O19((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D19_type() { long p = typeof(S).TypeHandle.Value; return (long)(p / 16); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I19_type() => O19(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D19_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p / 16); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I19_other() => O19((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O20(long p) => (long)(p % 64);
[MethodImpl(MethodImplOptions.NoInlining)] static long R20(long p) => (long)(p % 64);
[MethodImpl(MethodImplOptions.NoInlining)] static long D20_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p % 64); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I20_fieldA() => O20((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D20_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p % 64); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I20_fieldC() => O20((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D20_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p % 64); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I20_data() => O20((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D20_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p % 64); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I20_func() => O20((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D20_type() { long p = typeof(S).TypeHandle.Value; return (long)(p % 64); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I20_type() => O20(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D20_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p % 64); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I20_other() => O20((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O21(long p) => (long)((long)((ulong)p % 24));
[MethodImpl(MethodImplOptions.NoInlining)] static long R21(long p) => (long)((long)((ulong)p % 24));
[MethodImpl(MethodImplOptions.NoInlining)] static long D21_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)((ulong)p % 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I21_fieldA() => O21((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D21_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)((ulong)p % 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I21_fieldC() => O21((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D21_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)((ulong)p % 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I21_data() => O21((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D21_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)((ulong)p % 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I21_func() => O21((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D21_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)((ulong)p % 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I21_type() => O21(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D21_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)((ulong)p % 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I21_other() => O21((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O22(long p) => (long)(p + 5);
[MethodImpl(MethodImplOptions.NoInlining)] static long R22(long p) => (long)(p + 5);
[MethodImpl(MethodImplOptions.NoInlining)] static long D22_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p + 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I22_fieldA() => O22((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D22_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p + 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I22_fieldC() => O22((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D22_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p + 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I22_data() => O22((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D22_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p + 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I22_func() => O22((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D22_type() { long p = typeof(S).TypeHandle.Value; return (long)(p + 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I22_type() => O22(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D22_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p + 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I22_other() => O22((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O23(long p) => (long)(p - 5);
[MethodImpl(MethodImplOptions.NoInlining)] static long R23(long p) => (long)(p - 5);
[MethodImpl(MethodImplOptions.NoInlining)] static long D23_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p - 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I23_fieldA() => O23((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D23_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p - 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I23_fieldC() => O23((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D23_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p - 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I23_data() => O23((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D23_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p - 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I23_func() => O23((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D23_type() { long p = typeof(S).TypeHandle.Value; return (long)(p - 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I23_type() => O23(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D23_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p - 5); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I23_other() => O23((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O24(long p) => (long)(p + (1L << 24));
[MethodImpl(MethodImplOptions.NoInlining)] static long R24(long p) => (long)(p + (1L << 24));
[MethodImpl(MethodImplOptions.NoInlining)] static long D24_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p + (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I24_fieldA() => O24((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D24_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p + (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I24_fieldC() => O24((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D24_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p + (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I24_data() => O24((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D24_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p + (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I24_func() => O24((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D24_type() { long p = typeof(S).TypeHandle.Value; return (long)(p + (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I24_type() => O24(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D24_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p + (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I24_other() => O24((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O25(long p) => (long)(p - (1L << 24));
[MethodImpl(MethodImplOptions.NoInlining)] static long R25(long p) => (long)(p - (1L << 24));
[MethodImpl(MethodImplOptions.NoInlining)] static long D25_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p - (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I25_fieldA() => O25((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D25_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p - (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I25_fieldC() => O25((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D25_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p - (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I25_data() => O25((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D25_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p - (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I25_func() => O25((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D25_type() { long p = typeof(S).TypeHandle.Value; return (long)(p - (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I25_type() => O25(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D25_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p - (1L << 24)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I25_other() => O25((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O26(long p) => (long)(p + (1L << 40));
[MethodImpl(MethodImplOptions.NoInlining)] static long R26(long p) => (long)(p + (1L << 40));
[MethodImpl(MethodImplOptions.NoInlining)] static long D26_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p + (1L << 40)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I26_fieldA() => O26((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D26_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p + (1L << 40)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I26_fieldC() => O26((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D26_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p + (1L << 40)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I26_data() => O26((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D26_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p + (1L << 40)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I26_func() => O26((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D26_type() { long p = typeof(S).TypeHandle.Value; return (long)(p + (1L << 40)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I26_type() => O26(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D26_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p + (1L << 40)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I26_other() => O26((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O27(long p) => (long)(p + 0x7FFFFFFF);
[MethodImpl(MethodImplOptions.NoInlining)] static long R27(long p) => (long)(p + 0x7FFFFFFF);
[MethodImpl(MethodImplOptions.NoInlining)] static long D27_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p + 0x7FFFFFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I27_fieldA() => O27((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D27_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p + 0x7FFFFFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I27_fieldC() => O27((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D27_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p + 0x7FFFFFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I27_data() => O27((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D27_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p + 0x7FFFFFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I27_func() => O27((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D27_type() { long p = typeof(S).TypeHandle.Value; return (long)(p + 0x7FFFFFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I27_type() => O27(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D27_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p + 0x7FFFFFFF); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I27_other() => O27((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static double O28(long p) => (double)((double)p);
[MethodImpl(MethodImplOptions.NoInlining)] static double R28(long p) => (double)((double)p);
[MethodImpl(MethodImplOptions.NoInlining)] static double D28_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (double)((double)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I28_fieldA() => O28((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static double D28_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (double)((double)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I28_fieldC() => O28((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static double D28_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (double)((double)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I28_data() => O28((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static double D28_func() { long p = (nint)(delegate*<int, int>)&S.F; return (double)((double)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I28_func() => O28((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static double D28_type() { long p = typeof(S).TypeHandle.Value; return (double)((double)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I28_type() => O28(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static double D28_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (double)((double)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I28_other() => O28((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static double O29(long p) => (double)((float)p);
[MethodImpl(MethodImplOptions.NoInlining)] static double R29(long p) => (double)((float)p);
[MethodImpl(MethodImplOptions.NoInlining)] static double D29_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (double)((float)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I29_fieldA() => O29((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static double D29_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (double)((float)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I29_fieldC() => O29((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static double D29_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (double)((float)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I29_data() => O29((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static double D29_func() { long p = (nint)(delegate*<int, int>)&S.F; return (double)((float)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I29_func() => O29((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static double D29_type() { long p = typeof(S).TypeHandle.Value; return (double)((float)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I29_type() => O29(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static double D29_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (double)((float)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I29_other() => O29((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static double O30(long p) => (double)((double)(ulong)p);
[MethodImpl(MethodImplOptions.NoInlining)] static double R30(long p) => (double)((double)(ulong)p);
[MethodImpl(MethodImplOptions.NoInlining)] static double D30_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (double)((double)(ulong)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I30_fieldA() => O30((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static double D30_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (double)((double)(ulong)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I30_fieldC() => O30((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static double D30_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (double)((double)(ulong)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I30_data() => O30((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static double D30_func() { long p = (nint)(delegate*<int, int>)&S.F; return (double)((double)(ulong)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I30_func() => O30((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static double D30_type() { long p = typeof(S).TypeHandle.Value; return (double)((double)(ulong)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I30_type() => O30(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static double D30_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (double)((double)(ulong)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static double I30_other() => O30((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O31(long p) => (long)(p > 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R31(long p) => (long)(p > 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D31_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p > 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I31_fieldA() => O31((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D31_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p > 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I31_fieldC() => O31((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D31_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p > 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I31_data() => O31((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D31_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p > 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I31_func() => O31((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D31_type() { long p = typeof(S).TypeHandle.Value; return (long)(p > 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I31_type() => O31(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D31_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p > 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I31_other() => O31((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O32(long p) => (long)(p < 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R32(long p) => (long)(p < 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D32_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I32_fieldA() => O32((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D32_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I32_fieldC() => O32((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D32_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I32_data() => O32((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D32_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I32_func() => O32((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D32_type() { long p = typeof(S).TypeHandle.Value; return (long)(p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I32_type() => O32(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D32_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I32_other() => O32((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O33(long p) => (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R33(long p) => (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D33_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I33_fieldA() => O33((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D33_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I33_fieldC() => O33((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D33_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I33_data() => O33((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D33_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I33_func() => O33((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D33_type() { long p = typeof(S).TypeHandle.Value; return (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I33_type() => O33(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D33_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((ulong)p > 0x5C3A000000000000UL ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I33_other() => O33((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O34(long p) => (long)(p > 0x10000 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R34(long p) => (long)(p > 0x10000 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D34_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p > 0x10000 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I34_fieldA() => O34((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D34_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p > 0x10000 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I34_fieldC() => O34((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D34_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p > 0x10000 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I34_data() => O34((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D34_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p > 0x10000 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I34_func() => O34((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D34_type() { long p = typeof(S).TypeHandle.Value; return (long)(p > 0x10000 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I34_type() => O34(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D34_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p > 0x10000 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I34_other() => O34((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O35(long p) => (long)(p == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R35(long p) => (long)(p == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D35_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I35_fieldA() => O35((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D35_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I35_fieldC() => O35((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D35_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I35_data() => O35((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D35_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I35_func() => O35((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D35_type() { long p = typeof(S).TypeHandle.Value; return (long)(p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I35_type() => O35(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D35_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I35_other() => O35((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O36(long p) => (long)((int)p == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R36(long p) => (long)((int)p == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D36_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((int)p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I36_fieldA() => O36((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D36_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((int)p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I36_fieldC() => O36((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D36_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((int)p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I36_data() => O36((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D36_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((int)p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I36_func() => O36((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D36_type() { long p = typeof(S).TypeHandle.Value; return (long)((int)p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I36_type() => O36(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D36_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((int)p == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I36_other() => O36((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O37(long p) => (long)((p & 3) == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R37(long p) => (long)((p & 3) == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D37_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p & 3) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I37_fieldA() => O37((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D37_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p & 3) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I37_fieldC() => O37((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D37_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p & 3) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I37_data() => O37((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D37_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p & 3) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I37_func() => O37((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D37_type() { long p = typeof(S).TypeHandle.Value; return (long)((p & 3) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I37_type() => O37(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D37_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p & 3) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I37_other() => O37((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O38(long p) => (long)((p & 8) != 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R38(long p) => (long)((p & 8) != 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D38_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p & 8) != 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I38_fieldA() => O38((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D38_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p & 8) != 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I38_fieldC() => O38((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D38_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p & 8) != 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I38_data() => O38((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D38_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p & 8) != 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I38_func() => O38((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D38_type() { long p = typeof(S).TypeHandle.Value; return (long)((p & 8) != 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I38_type() => O38(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D38_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p & 8) != 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I38_other() => O38((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O39(long p) => (long)((uint)p > 0x7FFFFFFFu ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R39(long p) => (long)((uint)p > 0x7FFFFFFFu ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D39_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((uint)p > 0x7FFFFFFFu ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I39_fieldA() => O39((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D39_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((uint)p > 0x7FFFFFFFu ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I39_fieldC() => O39((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D39_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((uint)p > 0x7FFFFFFFu ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I39_data() => O39((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D39_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((uint)p > 0x7FFFFFFFu ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I39_func() => O39((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D39_type() { long p = typeof(S).TypeHandle.Value; return (long)((uint)p > 0x7FFFFFFFu ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I39_type() => O39(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D39_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((uint)p > 0x7FFFFFFFu ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I39_other() => O39((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O40(long p) => (long)(BitOperations.PopCount((ulong)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R40(long p) => (long)(BitOperations.PopCount((ulong)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D40_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(BitOperations.PopCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I40_fieldA() => O40((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D40_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(BitOperations.PopCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I40_fieldC() => O40((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D40_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(BitOperations.PopCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I40_data() => O40((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D40_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(BitOperations.PopCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I40_func() => O40((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D40_type() { long p = typeof(S).TypeHandle.Value; return (long)(BitOperations.PopCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I40_type() => O40(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D40_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(BitOperations.PopCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I40_other() => O40((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O41(long p) => (long)(BitOperations.LeadingZeroCount((ulong)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R41(long p) => (long)(BitOperations.LeadingZeroCount((ulong)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D41_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(BitOperations.LeadingZeroCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I41_fieldA() => O41((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D41_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(BitOperations.LeadingZeroCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I41_fieldC() => O41((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D41_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(BitOperations.LeadingZeroCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I41_data() => O41((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D41_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(BitOperations.LeadingZeroCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I41_func() => O41((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D41_type() { long p = typeof(S).TypeHandle.Value; return (long)(BitOperations.LeadingZeroCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I41_type() => O41(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D41_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(BitOperations.LeadingZeroCount((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I41_other() => O41((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O42(long p) => (long)(BitOperations.TrailingZeroCount(p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R42(long p) => (long)(BitOperations.TrailingZeroCount(p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D42_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(BitOperations.TrailingZeroCount(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I42_fieldA() => O42((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D42_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(BitOperations.TrailingZeroCount(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I42_fieldC() => O42((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D42_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(BitOperations.TrailingZeroCount(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I42_data() => O42((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D42_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(BitOperations.TrailingZeroCount(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I42_func() => O42((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D42_type() { long p = typeof(S).TypeHandle.Value; return (long)(BitOperations.TrailingZeroCount(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I42_type() => O42(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D42_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(BitOperations.TrailingZeroCount(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I42_other() => O42((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O43(long p) => (long)((long)BitOperations.RotateLeft((ulong)p, 13));
[MethodImpl(MethodImplOptions.NoInlining)] static long R43(long p) => (long)((long)BitOperations.RotateLeft((ulong)p, 13));
[MethodImpl(MethodImplOptions.NoInlining)] static long D43_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)BitOperations.RotateLeft((ulong)p, 13)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I43_fieldA() => O43((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D43_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)BitOperations.RotateLeft((ulong)p, 13)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I43_fieldC() => O43((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D43_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)BitOperations.RotateLeft((ulong)p, 13)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I43_data() => O43((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D43_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)BitOperations.RotateLeft((ulong)p, 13)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I43_func() => O43((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D43_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)BitOperations.RotateLeft((ulong)p, 13)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I43_type() => O43(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D43_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)BitOperations.RotateLeft((ulong)p, 13)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I43_other() => O43((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O44(long p) => (long)(BinaryPrimitives.ReverseEndianness((long)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R44(long p) => (long)(BinaryPrimitives.ReverseEndianness((long)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D44_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(BinaryPrimitives.ReverseEndianness((long)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I44_fieldA() => O44((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D44_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(BinaryPrimitives.ReverseEndianness((long)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I44_fieldC() => O44((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D44_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(BinaryPrimitives.ReverseEndianness((long)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I44_data() => O44((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D44_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(BinaryPrimitives.ReverseEndianness((long)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I44_func() => O44((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D44_type() { long p = typeof(S).TypeHandle.Value; return (long)(BinaryPrimitives.ReverseEndianness((long)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I44_type() => O44(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D44_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(BinaryPrimitives.ReverseEndianness((long)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I44_other() => O44((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O45(long p) => (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R45(long p) => (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D45_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I45_fieldA() => O45((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D45_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I45_fieldC() => O45((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D45_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I45_data() => O45((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D45_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I45_func() => O45((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D45_type() { long p = typeof(S).TypeHandle.Value; return (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I45_type() => O45(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D45_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I45_other() => O45((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O46(long p) => (long)((int)(p >> 32) + (int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R46(long p) => (long)((int)(p >> 32) + (int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D46_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((int)(p >> 32) + (int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I46_fieldA() => O46((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D46_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((int)(p >> 32) + (int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I46_fieldC() => O46((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D46_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((int)(p >> 32) + (int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I46_data() => O46((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D46_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((int)(p >> 32) + (int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I46_func() => O46((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D46_type() { long p = typeof(S).TypeHandle.Value; return (long)((int)(p >> 32) + (int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I46_type() => O46(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D46_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((int)(p >> 32) + (int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I46_other() => O46((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O47(long p) => (long)((p - (nint)Unsafe.AsPointer(ref S.a)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R47(long p) => (long)((p - (nint)Unsafe.AsPointer(ref S.a)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D47_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p - (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I47_fieldA() => O47((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D47_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p - (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I47_fieldC() => O47((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D47_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p - (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I47_data() => O47((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D47_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p - (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I47_func() => O47((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D47_type() { long p = typeof(S).TypeHandle.Value; return (long)((p - (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I47_type() => O47(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D47_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p - (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I47_other() => O47((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O48(long p) => (long)(((nint)Unsafe.AsPointer(ref S.a) - p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R48(long p) => (long)(((nint)Unsafe.AsPointer(ref S.a) - p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D48_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(((nint)Unsafe.AsPointer(ref S.a) - p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I48_fieldA() => O48((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D48_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(((nint)Unsafe.AsPointer(ref S.a) - p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I48_fieldC() => O48((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D48_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(((nint)Unsafe.AsPointer(ref S.a) - p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I48_data() => O48((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D48_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(((nint)Unsafe.AsPointer(ref S.a) - p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I48_func() => O48((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D48_type() { long p = typeof(S).TypeHandle.Value; return (long)(((nint)Unsafe.AsPointer(ref S.a) - p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I48_type() => O48(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D48_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(((nint)Unsafe.AsPointer(ref S.a) - p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I48_other() => O48((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O49(long p) => (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2));
[MethodImpl(MethodImplOptions.NoInlining)] static long R49(long p) => (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2));
[MethodImpl(MethodImplOptions.NoInlining)] static long D49_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I49_fieldA() => O49((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D49_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I49_fieldC() => O49((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D49_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I49_data() => O49((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D49_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I49_func() => O49((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D49_type() { long p = typeof(S).TypeHandle.Value; return (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I49_type() => O49(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D49_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I49_other() => O49((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O50(long p) => (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2));
[MethodImpl(MethodImplOptions.NoInlining)] static long R50(long p) => (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2));
[MethodImpl(MethodImplOptions.NoInlining)] static long D50_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I50_fieldA() => O50((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D50_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I50_fieldC() => O50((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D50_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I50_data() => O50((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D50_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I50_func() => O50((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D50_type() { long p = typeof(S).TypeHandle.Value; return (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I50_type() => O50(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D50_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I50_other() => O50((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O51(long p) => (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2));
[MethodImpl(MethodImplOptions.NoInlining)] static long R51(long p) => (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2));
[MethodImpl(MethodImplOptions.NoInlining)] static long D51_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I51_fieldA() => O51((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D51_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I51_fieldC() => O51((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D51_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I51_data() => O51((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D51_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I51_func() => O51((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D51_type() { long p = typeof(S).TypeHandle.Value; return (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I51_type() => O51(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D51_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I51_other() => O51((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O52(long p) => (long)(Math.Max(p, 0x12345678));
[MethodImpl(MethodImplOptions.NoInlining)] static long R52(long p) => (long)(Math.Max(p, 0x12345678));
[MethodImpl(MethodImplOptions.NoInlining)] static long D52_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Math.Max(p, 0x12345678)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I52_fieldA() => O52((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D52_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Math.Max(p, 0x12345678)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I52_fieldC() => O52((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D52_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Math.Max(p, 0x12345678)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I52_data() => O52((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D52_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Math.Max(p, 0x12345678)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I52_func() => O52((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D52_type() { long p = typeof(S).TypeHandle.Value; return (long)(Math.Max(p, 0x12345678)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I52_type() => O52(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D52_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Math.Max(p, 0x12345678)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I52_other() => O52((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O53(long p) => (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R53(long p) => (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D53_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I53_fieldA() => O53((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D53_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I53_fieldC() => O53((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D53_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I53_data() => O53((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D53_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I53_func() => O53((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D53_type() { long p = typeof(S).TypeHandle.Value; return (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I53_type() => O53(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D53_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I53_other() => O53((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O54(long p) => (long)((int)((nuint)p % 32) / 4);
[MethodImpl(MethodImplOptions.NoInlining)] static long R54(long p) => (long)((int)((nuint)p % 32) / 4);
[MethodImpl(MethodImplOptions.NoInlining)] static long D54_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((int)((nuint)p % 32) / 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I54_fieldA() => O54((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D54_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((int)((nuint)p % 32) / 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I54_fieldC() => O54((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D54_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((int)((nuint)p % 32) / 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I54_data() => O54((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D54_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((int)((nuint)p % 32) / 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I54_func() => O54((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D54_type() { long p = typeof(S).TypeHandle.Value; return (long)((int)((nuint)p % 32) / 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I54_type() => O54(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D54_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((int)((nuint)p % 32) / 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I54_other() => O54((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O55(long p) => (long)(unchecked((int)p * 31 + (int)(p >> 32)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R55(long p) => (long)(unchecked((int)p * 31 + (int)(p >> 32)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D55_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(unchecked((int)p * 31 + (int)(p >> 32))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I55_fieldA() => O55((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D55_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(unchecked((int)p * 31 + (int)(p >> 32))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I55_fieldC() => O55((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D55_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(unchecked((int)p * 31 + (int)(p >> 32))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I55_data() => O55((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D55_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(unchecked((int)p * 31 + (int)(p >> 32))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I55_func() => O55((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D55_type() { long p = typeof(S).TypeHandle.Value; return (long)(unchecked((int)p * 31 + (int)(p >> 32))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I55_type() => O55(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D55_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(unchecked((int)p * 31 + (int)(p >> 32))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I55_other() => O55((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O56(long p) => (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R56(long p) => (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D56_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I56_fieldA() => O56((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D56_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I56_fieldC() => O56((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D56_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I56_data() => O56((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D56_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I56_func() => O56((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D56_type() { long p = typeof(S).TypeHandle.Value; return (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I56_type() => O56(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D56_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I56_other() => O56((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O57(long p) => (long)(*(byte*)&p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R57(long p) => (long)(*(byte*)&p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D57_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(*(byte*)&p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I57_fieldA() => O57((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D57_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(*(byte*)&p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I57_fieldC() => O57((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D57_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(*(byte*)&p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I57_data() => O57((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D57_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(*(byte*)&p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I57_func() => O57((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D57_type() { long p = typeof(S).TypeHandle.Value; return (long)(*(byte*)&p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I57_type() => O57(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D57_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(*(byte*)&p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I57_other() => O57((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O58(long p) => (long)(((int*)&p)[1]);
[MethodImpl(MethodImplOptions.NoInlining)] static long R58(long p) => (long)(((int*)&p)[1]);
[MethodImpl(MethodImplOptions.NoInlining)] static long D58_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(((int*)&p)[1]); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I58_fieldA() => O58((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D58_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(((int*)&p)[1]); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I58_fieldC() => O58((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D58_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(((int*)&p)[1]); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I58_data() => O58((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D58_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(((int*)&p)[1]); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I58_func() => O58((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D58_type() { long p = typeof(S).TypeHandle.Value; return (long)(((int*)&p)[1]); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I58_type() => O58(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D58_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(((int*)&p)[1]); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I58_other() => O58((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O59(long p) => (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1));
[MethodImpl(MethodImplOptions.NoInlining)] static long R59(long p) => (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1));
[MethodImpl(MethodImplOptions.NoInlining)] static long D59_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I59_fieldA() => O59((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D59_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I59_fieldC() => O59((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D59_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I59_data() => O59((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D59_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I59_func() => O59((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D59_type() { long p = typeof(S).TypeHandle.Value; return (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I59_type() => O59(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D59_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I59_other() => O59((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O60(long p) => (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar());
[MethodImpl(MethodImplOptions.NoInlining)] static long R60(long p) => (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar());
[MethodImpl(MethodImplOptions.NoInlining)] static long D60_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I60_fieldA() => O60((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D60_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I60_fieldC() => O60((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D60_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I60_data() => O60((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D60_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I60_func() => O60((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D60_type() { long p = typeof(S).TypeHandle.Value; return (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I60_type() => O60(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D60_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I60_other() => O60((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O61(long p) => (long)(Vector128.Create((int)p).AsInt64().GetElement(1));
[MethodImpl(MethodImplOptions.NoInlining)] static long R61(long p) => (long)(Vector128.Create((int)p).AsInt64().GetElement(1));
[MethodImpl(MethodImplOptions.NoInlining)] static long D61_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.Create((int)p).AsInt64().GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I61_fieldA() => O61((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D61_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.Create((int)p).AsInt64().GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I61_fieldC() => O61((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D61_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.Create((int)p).AsInt64().GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I61_data() => O61((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D61_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.Create((int)p).AsInt64().GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I61_func() => O61((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D61_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.Create((int)p).AsInt64().GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I61_type() => O61(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D61_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.Create((int)p).AsInt64().GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I61_other() => O61((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O62(long p) => (long)(Vector128.Create(p).AsInt32().GetElement(3));
[MethodImpl(MethodImplOptions.NoInlining)] static long R62(long p) => (long)(Vector128.Create(p).AsInt32().GetElement(3));
[MethodImpl(MethodImplOptions.NoInlining)] static long D62_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.Create(p).AsInt32().GetElement(3)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I62_fieldA() => O62((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D62_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.Create(p).AsInt32().GetElement(3)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I62_fieldC() => O62((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D62_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.Create(p).AsInt32().GetElement(3)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I62_data() => O62((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D62_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.Create(p).AsInt32().GetElement(3)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I62_func() => O62((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D62_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.Create(p).AsInt32().GetElement(3)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I62_type() => O62(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D62_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.Create(p).AsInt32().GetElement(3)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I62_other() => O62((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O63(long p) => (long)((~Vector128.Create(p)).GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long R63(long p) => (long)((~Vector128.Create(p)).GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long D63_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((~Vector128.Create(p)).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I63_fieldA() => O63((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D63_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((~Vector128.Create(p)).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I63_fieldC() => O63((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D63_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((~Vector128.Create(p)).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I63_data() => O63((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D63_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((~Vector128.Create(p)).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I63_func() => O63((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D63_type() { long p = typeof(S).TypeHandle.Value; return (long)((~Vector128.Create(p)).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I63_type() => O63(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D63_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((~Vector128.Create(p)).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I63_other() => O63((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O64(long p) => (long)((Vector128.Create(p) >> 7).GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long R64(long p) => (long)((Vector128.Create(p) >> 7).GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long D64_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((Vector128.Create(p) >> 7).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I64_fieldA() => O64((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D64_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((Vector128.Create(p) >> 7).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I64_fieldC() => O64((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D64_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((Vector128.Create(p) >> 7).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I64_data() => O64((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D64_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((Vector128.Create(p) >> 7).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I64_func() => O64((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D64_type() { long p = typeof(S).TypeHandle.Value; return (long)((Vector128.Create(p) >> 7).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I64_type() => O64(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D64_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((Vector128.Create(p) >> 7).GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I64_other() => O64((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O65(long p) => (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits());
[MethodImpl(MethodImplOptions.NoInlining)] static long R65(long p) => (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits());
[MethodImpl(MethodImplOptions.NoInlining)] static long D65_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I65_fieldA() => O65((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D65_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I65_fieldC() => O65((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D65_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I65_data() => O65((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D65_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I65_func() => O65((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D65_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I65_type() => O65(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D65_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.Create(p).AsByte().ExtractMostSignificantBits()); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I65_other() => O65((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O66(long p) => (long)(Vector128.Create(p, p + 1).GetElement(1));
[MethodImpl(MethodImplOptions.NoInlining)] static long R66(long p) => (long)(Vector128.Create(p, p + 1).GetElement(1));
[MethodImpl(MethodImplOptions.NoInlining)] static long D66_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.Create(p, p + 1).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I66_fieldA() => O66((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D66_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.Create(p, p + 1).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I66_fieldC() => O66((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D66_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.Create(p, p + 1).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I66_data() => O66((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D66_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.Create(p, p + 1).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I66_func() => O66((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D66_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.Create(p, p + 1).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I66_type() => O66(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D66_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.Create(p, p + 1).GetElement(1)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I66_other() => O66((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O67(long p) => (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long R67(long p) => (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long D67_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I67_fieldA() => O67((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D67_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I67_fieldC() => O67((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D67_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I67_data() => O67((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D67_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I67_func() => O67((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D67_type() { long p = typeof(S).TypeHandle.Value; return (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I67_type() => O67(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D67_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I67_other() => O67((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O68(long p) => (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R68(long p) => (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D68_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I68_fieldA() => O68((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D68_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I68_fieldC() => O68((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D68_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I68_data() => O68((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D68_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I68_func() => O68((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D68_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I68_type() => O68(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D68_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I68_other() => O68((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O69(long p) => (long)(Vector64.Create(p).AsInt32().GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long R69(long p) => (long)(Vector64.Create(p).AsInt32().GetElement(0));
[MethodImpl(MethodImplOptions.NoInlining)] static long D69_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector64.Create(p).AsInt32().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I69_fieldA() => O69((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D69_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector64.Create(p).AsInt32().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I69_fieldC() => O69((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D69_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector64.Create(p).AsInt32().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I69_data() => O69((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D69_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector64.Create(p).AsInt32().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I69_func() => O69((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D69_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector64.Create(p).AsInt32().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I69_type() => O69(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D69_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector64.Create(p).AsInt32().GetElement(0)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I69_other() => O69((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O70(long p) => (long)(Vector256.Create(p).AsInt32().GetElement(6));
[MethodImpl(MethodImplOptions.NoInlining)] static long R70(long p) => (long)(Vector256.Create(p).AsInt32().GetElement(6));
[MethodImpl(MethodImplOptions.NoInlining)] static long D70_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector256.Create(p).AsInt32().GetElement(6)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I70_fieldA() => O70((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D70_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector256.Create(p).AsInt32().GetElement(6)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I70_fieldC() => O70((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D70_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector256.Create(p).AsInt32().GetElement(6)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I70_data() => O70((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D70_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector256.Create(p).AsInt32().GetElement(6)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I70_func() => O70((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D70_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector256.Create(p).AsInt32().GetElement(6)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I70_type() => O70(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D70_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector256.Create(p).AsInt32().GetElement(6)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I70_other() => O70((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O71(long p) => (long)(Vector128.Sum(Vector128.Create(p).AsInt32()));
[MethodImpl(MethodImplOptions.NoInlining)] static long R71(long p) => (long)(Vector128.Sum(Vector128.Create(p).AsInt32()));
[MethodImpl(MethodImplOptions.NoInlining)] static long D71_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.Sum(Vector128.Create(p).AsInt32())); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I71_fieldA() => O71((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D71_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.Sum(Vector128.Create(p).AsInt32())); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I71_fieldC() => O71((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D71_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.Sum(Vector128.Create(p).AsInt32())); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I71_data() => O71((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D71_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.Sum(Vector128.Create(p).AsInt32())); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I71_func() => O71((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D71_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.Sum(Vector128.Create(p).AsInt32())); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I71_type() => O71(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D71_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.Sum(Vector128.Create(p).AsInt32())); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I71_other() => O71((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O72(long p) => (long)(Vector128.Create(5, p).AsInt32().GetElement(2));
[MethodImpl(MethodImplOptions.NoInlining)] static long R72(long p) => (long)(Vector128.Create(5, p).AsInt32().GetElement(2));
[MethodImpl(MethodImplOptions.NoInlining)] static long D72_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Vector128.Create(5, p).AsInt32().GetElement(2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I72_fieldA() => O72((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D72_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Vector128.Create(5, p).AsInt32().GetElement(2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I72_fieldC() => O72((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D72_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Vector128.Create(5, p).AsInt32().GetElement(2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I72_data() => O72((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D72_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Vector128.Create(5, p).AsInt32().GetElement(2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I72_func() => O72((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D72_type() { long p = typeof(S).TypeHandle.Value; return (long)(Vector128.Create(5, p).AsInt32().GetElement(2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I72_type() => O72(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D72_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Vector128.Create(5, p).AsInt32().GetElement(2)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I72_other() => O72((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O73(long p) => (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4);
[MethodImpl(MethodImplOptions.NoInlining)] static long R73(long p) => (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4);
[MethodImpl(MethodImplOptions.NoInlining)] static long D73_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I73_fieldA() => O73((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D73_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I73_fieldC() => O73((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D73_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I73_data() => O73((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D73_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I73_func() => O73((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D73_type() { long p = typeof(S).TypeHandle.Value; return (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I73_type() => O73(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D73_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I73_other() => O73((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O74(long p) => (long)(BitOperations.Log2((ulong)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R74(long p) => (long)(BitOperations.Log2((ulong)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D74_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(BitOperations.Log2((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I74_fieldA() => O74((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D74_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(BitOperations.Log2((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I74_fieldC() => O74((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D74_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(BitOperations.Log2((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I74_data() => O74((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D74_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(BitOperations.Log2((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I74_func() => O74((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D74_type() { long p = typeof(S).TypeHandle.Value; return (long)(BitOperations.Log2((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I74_type() => O74(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D74_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(BitOperations.Log2((ulong)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I74_other() => O74((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O75(long p) => (long)(Math.Abs(p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R75(long p) => (long)(Math.Abs(p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D75_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Math.Abs(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I75_fieldA() => O75((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D75_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Math.Abs(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I75_fieldC() => O75((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D75_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Math.Abs(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I75_data() => O75((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D75_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Math.Abs(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I75_func() => O75((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D75_type() { long p = typeof(S).TypeHandle.Value; return (long)(Math.Abs(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I75_type() => O75(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D75_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Math.Abs(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I75_other() => O75((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O76(long p) => (long)(Math.Clamp(p, 0L, 1000L));
[MethodImpl(MethodImplOptions.NoInlining)] static long R76(long p) => (long)(Math.Clamp(p, 0L, 1000L));
[MethodImpl(MethodImplOptions.NoInlining)] static long D76_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Math.Clamp(p, 0L, 1000L)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I76_fieldA() => O76((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D76_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Math.Clamp(p, 0L, 1000L)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I76_fieldC() => O76((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D76_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Math.Clamp(p, 0L, 1000L)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I76_data() => O76((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D76_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Math.Clamp(p, 0L, 1000L)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I76_func() => O76((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D76_type() { long p = typeof(S).TypeHandle.Value; return (long)(Math.Clamp(p, 0L, 1000L)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I76_type() => O76(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D76_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Math.Clamp(p, 0L, 1000L)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I76_other() => O76((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O77(long p) => (long)((long)Math.BigMul((uint)p, 3u));
[MethodImpl(MethodImplOptions.NoInlining)] static long R77(long p) => (long)((long)Math.BigMul((uint)p, 3u));
[MethodImpl(MethodImplOptions.NoInlining)] static long D77_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)Math.BigMul((uint)p, 3u)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I77_fieldA() => O77((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D77_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)Math.BigMul((uint)p, 3u)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I77_fieldC() => O77((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D77_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)Math.BigMul((uint)p, 3u)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I77_data() => O77((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D77_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)Math.BigMul((uint)p, 3u)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I77_func() => O77((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D77_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)Math.BigMul((uint)p, 3u)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I77_type() => O77(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D77_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)Math.BigMul((uint)p, 3u)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I77_other() => O77((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O78(long p) => (long)(Math.Sign(p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R78(long p) => (long)(Math.Sign(p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D78_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(Math.Sign(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I78_fieldA() => O78((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D78_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(Math.Sign(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I78_fieldC() => O78((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D78_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(Math.Sign(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I78_data() => O78((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D78_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(Math.Sign(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I78_func() => O78((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D78_type() { long p = typeof(S).TypeHandle.Value; return (long)(Math.Sign(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I78_type() => O78(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D78_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(Math.Sign(p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I78_other() => O78((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O79(long p) => (long)((long)((UInt128)(ulong)p >> 8));
[MethodImpl(MethodImplOptions.NoInlining)] static long R79(long p) => (long)((long)((UInt128)(ulong)p >> 8));
[MethodImpl(MethodImplOptions.NoInlining)] static long D79_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)((UInt128)(ulong)p >> 8)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I79_fieldA() => O79((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D79_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)((UInt128)(ulong)p >> 8)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I79_fieldC() => O79((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D79_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)((UInt128)(ulong)p >> 8)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I79_data() => O79((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D79_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)((UInt128)(ulong)p >> 8)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I79_func() => O79((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D79_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)((UInt128)(ulong)p >> 8)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I79_type() => O79(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D79_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)((UInt128)(ulong)p >> 8)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I79_other() => O79((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O80(long p) => (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R80(long p) => (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D80_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I80_fieldA() => O80((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D80_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I80_fieldC() => O80((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D80_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I80_data() => O80((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D80_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I80_func() => O80((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D80_type() { long p = typeof(S).TypeHandle.Value; return (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I80_type() => O80(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D80_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p & 0xFFFF) * 1.5 > 100 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I80_other() => O80((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O81(long p) => (long)(p > int.MaxValue ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R81(long p) => (long)(p > int.MaxValue ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D81_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p > int.MaxValue ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I81_fieldA() => O81((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D81_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p > int.MaxValue ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I81_fieldC() => O81((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D81_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p > int.MaxValue ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I81_data() => O81((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D81_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p > int.MaxValue ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I81_func() => O81((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D81_type() { long p = typeof(S).TypeHandle.Value; return (long)(p > int.MaxValue ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I81_type() => O81(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D81_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p > int.MaxValue ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I81_other() => O81((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O82(long p) => (long)(checked((int)(p & 0x7FFFFFFF)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R82(long p) => (long)(checked((int)(p & 0x7FFFFFFF)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D82_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(checked((int)(p & 0x7FFFFFFF))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I82_fieldA() => O82((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D82_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(checked((int)(p & 0x7FFFFFFF))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I82_fieldC() => O82((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D82_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(checked((int)(p & 0x7FFFFFFF))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I82_data() => O82((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D82_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(checked((int)(p & 0x7FFFFFFF))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I82_func() => O82((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D82_type() { long p = typeof(S).TypeHandle.Value; return (long)(checked((int)(p & 0x7FFFFFFF))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I82_type() => O82(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D82_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(checked((int)(p & 0x7FFFFFFF))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I82_other() => O82((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O83(long p) => (long)((long)unchecked((ushort)(p >> 16)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R83(long p) => (long)((long)unchecked((ushort)(p >> 16)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D83_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)unchecked((ushort)(p >> 16))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I83_fieldA() => O83((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D83_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)unchecked((ushort)(p >> 16))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I83_fieldC() => O83((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D83_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)unchecked((ushort)(p >> 16))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I83_data() => O83((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D83_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)unchecked((ushort)(p >> 16))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I83_func() => O83((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D83_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)unchecked((ushort)(p >> 16))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I83_type() => O83(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D83_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)unchecked((ushort)(p >> 16))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I83_other() => O83((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O84(long p) => (long)((long)Math.Sqrt((double)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long R84(long p) => (long)((long)Math.Sqrt((double)p));
[MethodImpl(MethodImplOptions.NoInlining)] static long D84_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((long)Math.Sqrt((double)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I84_fieldA() => O84((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D84_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((long)Math.Sqrt((double)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I84_fieldC() => O84((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D84_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((long)Math.Sqrt((double)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I84_data() => O84((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D84_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((long)Math.Sqrt((double)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I84_func() => O84((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D84_type() { long p = typeof(S).TypeHandle.Value; return (long)((long)Math.Sqrt((double)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I84_type() => O84(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D84_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((long)Math.Sqrt((double)p)); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I84_other() => O84((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O85(long p) => (long)(-(int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R85(long p) => (long)(-(int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D85_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(-(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I85_fieldA() => O85((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D85_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(-(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I85_fieldC() => O85((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D85_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(-(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I85_data() => O85((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D85_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(-(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I85_func() => O85((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D85_type() { long p = typeof(S).TypeHandle.Value; return (long)(-(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I85_type() => O85(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D85_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(-(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I85_other() => O85((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O86(long p) => (long)(~(int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R86(long p) => (long)(~(int)p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D86_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(~(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I86_fieldA() => O86((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D86_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(~(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I86_fieldC() => O86((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D86_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(~(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I86_data() => O86((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D86_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(~(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I86_func() => O86((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D86_type() { long p = typeof(S).TypeHandle.Value; return (long)(~(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I86_type() => O86(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D86_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(~(int)p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I86_other() => O86((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O87(long p) => (long)((int)p < 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R87(long p) => (long)((int)p < 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D87_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((int)p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I87_fieldA() => O87((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D87_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((int)p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I87_fieldC() => O87((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D87_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((int)p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I87_data() => O87((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D87_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((int)p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I87_func() => O87((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D87_type() { long p = typeof(S).TypeHandle.Value; return (long)((int)p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I87_type() => O87(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D87_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((int)p < 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I87_other() => O87((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O88(long p) => (long)((p | (nint)Unsafe.AsPointer(ref S.a)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R88(long p) => (long)((p | (nint)Unsafe.AsPointer(ref S.a)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D88_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p | (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I88_fieldA() => O88((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D88_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p | (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I88_fieldC() => O88((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D88_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p | (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I88_data() => O88((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D88_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p | (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I88_func() => O88((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D88_type() { long p = typeof(S).TypeHandle.Value; return (long)((p | (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I88_type() => O88(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D88_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p | (nint)Unsafe.AsPointer(ref S.a))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I88_other() => O88((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O89(long p) => (long)((p ^ (nint)Unsafe.AsPointer(ref T.x)));
[MethodImpl(MethodImplOptions.NoInlining)] static long R89(long p) => (long)((p ^ (nint)Unsafe.AsPointer(ref T.x)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D89_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p ^ (nint)Unsafe.AsPointer(ref T.x))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I89_fieldA() => O89((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D89_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p ^ (nint)Unsafe.AsPointer(ref T.x))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I89_fieldC() => O89((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D89_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p ^ (nint)Unsafe.AsPointer(ref T.x))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I89_data() => O89((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D89_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p ^ (nint)Unsafe.AsPointer(ref T.x))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I89_func() => O89((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D89_type() { long p = typeof(S).TypeHandle.Value; return (long)((p ^ (nint)Unsafe.AsPointer(ref T.x))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I89_type() => O89(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D89_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p ^ (nint)Unsafe.AsPointer(ref T.x))); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I89_other() => O89((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O90(long p) => (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1);
[MethodImpl(MethodImplOptions.NoInlining)] static long R90(long p) => (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1);
[MethodImpl(MethodImplOptions.NoInlining)] static long D90_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I90_fieldA() => O90((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D90_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I90_fieldC() => O90((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D90_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I90_data() => O90((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D90_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I90_func() => O90((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D90_type() { long p = typeof(S).TypeHandle.Value; return (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I90_type() => O90(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D90_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((p + (nint)Unsafe.AsPointer(ref S.c)) >> 1); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I90_other() => O90((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O91(long p) => (long)(5 - p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R91(long p) => (long)(5 - p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D91_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(5 - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I91_fieldA() => O91((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D91_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(5 - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I91_fieldC() => O91((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D91_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(5 - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I91_data() => O91((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D91_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(5 - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I91_func() => O91((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D91_type() { long p = typeof(S).TypeHandle.Value; return (long)(5 - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I91_type() => O91(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D91_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(5 - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I91_other() => O91((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O92(long p) => (long)((1L << 50) - p);
[MethodImpl(MethodImplOptions.NoInlining)] static long R92(long p) => (long)((1L << 50) - p);
[MethodImpl(MethodImplOptions.NoInlining)] static long D92_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)((1L << 50) - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I92_fieldA() => O92((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D92_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)((1L << 50) - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I92_fieldC() => O92((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D92_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)((1L << 50) - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I92_data() => O92((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D92_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)((1L << 50) - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I92_func() => O92((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D92_type() { long p = typeof(S).TypeHandle.Value; return (long)((1L << 50) - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I92_type() => O92(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D92_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)((1L << 50) - p); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I92_other() => O92((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O93(long p) => (long)(p % 1000 == 7 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R93(long p) => (long)(p % 1000 == 7 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D93_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p % 1000 == 7 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I93_fieldA() => O93((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D93_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p % 1000 == 7 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I93_fieldC() => O93((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D93_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p % 1000 == 7 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I93_data() => O93((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D93_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p % 1000 == 7 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I93_func() => O93((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D93_type() { long p = typeof(S).TypeHandle.Value; return (long)(p % 1000 == 7 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I93_type() => O93(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D93_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p % 1000 == 7 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I93_other() => O93((nint)Unsafe.AsPointer(ref T.x));
[MethodImpl(MethodImplOptions.AggressiveInlining)] static long O94(long p) => (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long R94(long p) => (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2);
[MethodImpl(MethodImplOptions.NoInlining)] static long D94_fieldA() { long p = (nint)Unsafe.AsPointer(ref S.a); return (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I94_fieldA() => O94((nint)Unsafe.AsPointer(ref S.a));
[MethodImpl(MethodImplOptions.NoInlining)] static long D94_fieldC() { long p = (nint)Unsafe.AsPointer(ref S.c); return (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I94_fieldC() => O94((nint)Unsafe.AsPointer(ref S.c));
[MethodImpl(MethodImplOptions.NoInlining)] static long D94_data() { long p = (nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)); return (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I94_data() => O94((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)));
[MethodImpl(MethodImplOptions.NoInlining)] static long D94_func() { long p = (nint)(delegate*<int, int>)&S.F; return (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I94_func() => O94((nint)(delegate*<int, int>)&S.F);
[MethodImpl(MethodImplOptions.NoInlining)] static long D94_type() { long p = typeof(S).TypeHandle.Value; return (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I94_type() => O94(typeof(S).TypeHandle.Value);
[MethodImpl(MethodImplOptions.NoInlining)] static long D94_other() { long p = (nint)Unsafe.AsPointer(ref T.x); return (long)(p != 0 && (p & (p - 1)) == 0 ? 1 : 2); }
[MethodImpl(MethodImplOptions.NoInlining)] static long I94_other() => O94((nint)Unsafe.AsPointer(ref T.x));
static int Main() {
Check("direct fieldA (int)p", D0_fieldA(), R0(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (int)p", I0_fieldA(), R0(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (int)p", D0_fieldC(), R0(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (int)p", I0_fieldC(), R0(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (int)p", D0_data(), R0(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (int)p", I0_data(), R0(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (int)p", D0_func(), R0(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (int)p", I0_func(), R0(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (int)p", D0_type(), R0(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (int)p", I0_type(), R0(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (int)p", D0_other(), R0(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (int)p", I0_other(), R0(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (uint)p", D1_fieldA(), R1(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (uint)p", I1_fieldA(), R1(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (uint)p", D1_fieldC(), R1(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (uint)p", I1_fieldC(), R1(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (uint)p", D1_data(), R1(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (uint)p", I1_data(), R1(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (uint)p", D1_func(), R1(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (uint)p", I1_func(), R1(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (uint)p", D1_type(), R1(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (uint)p", I1_type(), R1(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (uint)p", D1_other(), R1(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (uint)p", I1_other(), R1(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (short)p", D2_fieldA(), R2(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (short)p", I2_fieldA(), R2(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (short)p", D2_fieldC(), R2(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (short)p", I2_fieldC(), R2(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (short)p", D2_data(), R2(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (short)p", I2_data(), R2(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (short)p", D2_func(), R2(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (short)p", I2_func(), R2(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (short)p", D2_type(), R2(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (short)p", I2_type(), R2(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (short)p", D2_other(), R2(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (short)p", I2_other(), R2(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (ushort)p", D3_fieldA(), R3(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (ushort)p", I3_fieldA(), R3(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (ushort)p", D3_fieldC(), R3(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (ushort)p", I3_fieldC(), R3(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (ushort)p", D3_data(), R3(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (ushort)p", I3_data(), R3(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (ushort)p", D3_func(), R3(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (ushort)p", I3_func(), R3(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (ushort)p", D3_type(), R3(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (ushort)p", I3_type(), R3(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (ushort)p", D3_other(), R3(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (ushort)p", I3_other(), R3(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (byte)p", D4_fieldA(), R4(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (byte)p", I4_fieldA(), R4(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (byte)p", D4_fieldC(), R4(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (byte)p", I4_fieldC(), R4(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (byte)p", D4_data(), R4(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (byte)p", I4_data(), R4(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (byte)p", D4_func(), R4(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (byte)p", I4_func(), R4(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (byte)p", D4_type(), R4(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (byte)p", I4_type(), R4(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (byte)p", D4_other(), R4(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (byte)p", I4_other(), R4(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (sbyte)p", D5_fieldA(), R5(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (sbyte)p", I5_fieldA(), R5(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (sbyte)p", D5_fieldC(), R5(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (sbyte)p", I5_fieldC(), R5(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (sbyte)p", D5_data(), R5(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (sbyte)p", I5_data(), R5(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (sbyte)p", D5_func(), R5(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (sbyte)p", I5_func(), R5(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (sbyte)p", D5_type(), R5(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (sbyte)p", I5_type(), R5(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (sbyte)p", D5_other(), R5(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (sbyte)p", I5_other(), R5(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (ulong)(uint)p", D6_fieldA(), R6(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (ulong)(uint)p", I6_fieldA(), R6(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (ulong)(uint)p", D6_fieldC(), R6(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (ulong)(uint)p", I6_fieldC(), R6(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (ulong)(uint)p", D6_data(), R6(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (ulong)(uint)p", I6_data(), R6(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (ulong)(uint)p", D6_func(), R6(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (ulong)(uint)p", I6_func(), R6(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (ulong)(uint)p", D6_type(), R6(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (ulong)(uint)p", I6_type(), R6(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (ulong)(uint)p", D6_other(), R6(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (ulong)(uint)p", I6_other(), R6(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)(int)p", D7_fieldA(), R7(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)(int)p", I7_fieldA(), R7(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)(int)p", D7_fieldC(), R7(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)(int)p", I7_fieldC(), R7(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)(int)p", D7_data(), R7(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)(int)p", I7_data(), R7(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)(int)p", D7_func(), R7(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)(int)p", I7_func(), R7(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)(int)p", D7_type(), R7(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)(int)p", I7_type(), R7(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)(int)p", D7_other(), R7(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)(int)p", I7_other(), R7(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA -p", D8_fieldA(), R8(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA -p", I8_fieldA(), R8(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC -p", D8_fieldC(), R8(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC -p", I8_fieldC(), R8(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data -p", D8_data(), R8(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data -p", I8_data(), R8(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func -p", D8_func(), R8(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func -p", I8_func(), R8(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type -p", D8_type(), R8(Hide(typeof(S).TypeHandle.Value))); Check("inlined type -p", I8_type(), R8(Hide(typeof(S).TypeHandle.Value)));
Check("direct other -p", D8_other(), R8(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other -p", I8_other(), R8(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA ~p", D9_fieldA(), R9(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA ~p", I9_fieldA(), R9(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC ~p", D9_fieldC(), R9(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC ~p", I9_fieldC(), R9(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data ~p", D9_data(), R9(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data ~p", I9_data(), R9(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func ~p", D9_func(), R9(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func ~p", I9_func(), R9(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type ~p", D9_type(), R9(Hide(typeof(S).TypeHandle.Value))); Check("inlined type ~p", I9_type(), R9(Hide(typeof(S).TypeHandle.Value)));
Check("direct other ~p", D9_other(), R9(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other ~p", I9_other(), R9(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p >> 3", D10_fieldA(), R10(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p >> 3", I10_fieldA(), R10(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p >> 3", D10_fieldC(), R10(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p >> 3", I10_fieldC(), R10(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p >> 3", D10_data(), R10(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p >> 3", I10_data(), R10(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p >> 3", D10_func(), R10(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p >> 3", I10_func(), R10(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p >> 3", D10_type(), R10(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p >> 3", I10_type(), R10(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p >> 3", D10_other(), R10(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p >> 3", I10_other(), R10(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)((ulong)p >> 32)", D11_fieldA(), R11(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)((ulong)p >> 32)", I11_fieldA(), R11(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)((ulong)p >> 32)", D11_fieldC(), R11(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)((ulong)p >> 32)", I11_fieldC(), R11(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)((ulong)p >> 32)", D11_data(), R11(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)((ulong)p >> 32)", I11_data(), R11(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)((ulong)p >> 32)", D11_func(), R11(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)((ulong)p >> 32)", I11_func(), R11(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)((ulong)p >> 32)", D11_type(), R11(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)((ulong)p >> 32)", I11_type(), R11(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)((ulong)p >> 32)", D11_other(), R11(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)((ulong)p >> 32)", I11_other(), R11(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p << 5", D12_fieldA(), R12(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p << 5", I12_fieldA(), R12(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p << 5", D12_fieldC(), R12(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p << 5", I12_fieldC(), R12(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p << 5", D12_data(), R12(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p << 5", I12_data(), R12(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p << 5", D12_func(), R12(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p << 5", I12_func(), R12(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p << 5", D12_type(), R12(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p << 5", I12_type(), R12(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p << 5", D12_other(), R12(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p << 5", I12_other(), R12(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p & 7", D13_fieldA(), R13(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p & 7", I13_fieldA(), R13(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p & 7", D13_fieldC(), R13(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p & 7", I13_fieldC(), R13(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p & 7", D13_data(), R13(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p & 7", I13_data(), R13(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p & 7", D13_func(), R13(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p & 7", I13_func(), R13(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p & 7", D13_type(), R13(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p & 7", I13_type(), R13(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p & 7", D13_other(), R13(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p & 7", I13_other(), R13(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p & 0xFFF", D14_fieldA(), R14(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p & 0xFFF", I14_fieldA(), R14(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p & 0xFFF", D14_fieldC(), R14(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p & 0xFFF", I14_fieldC(), R14(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p & 0xFFF", D14_data(), R14(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p & 0xFFF", I14_data(), R14(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p & 0xFFF", D14_func(), R14(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p & 0xFFF", I14_func(), R14(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p & 0xFFF", D14_type(), R14(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p & 0xFFF", I14_type(), R14(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p & 0xFFF", D14_other(), R14(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p & 0xFFF", I14_other(), R14(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p & ~15L", D15_fieldA(), R15(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p & ~15L", I15_fieldA(), R15(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p & ~15L", D15_fieldC(), R15(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p & ~15L", I15_fieldC(), R15(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p & ~15L", D15_data(), R15(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p & ~15L", I15_data(), R15(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p & ~15L", D15_func(), R15(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p & ~15L", I15_func(), R15(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p & ~15L", D15_type(), R15(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p & ~15L", I15_type(), R15(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p & ~15L", D15_other(), R15(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p & ~15L", I15_other(), R15(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p | 1", D16_fieldA(), R16(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p | 1", I16_fieldA(), R16(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p | 1", D16_fieldC(), R16(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p | 1", I16_fieldC(), R16(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p | 1", D16_data(), R16(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p | 1", I16_data(), R16(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p | 1", D16_func(), R16(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p | 1", I16_func(), R16(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p | 1", D16_type(), R16(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p | 1", I16_type(), R16(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p | 1", D16_other(), R16(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p | 1", I16_other(), R16(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p ^ 0x55", D17_fieldA(), R17(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p ^ 0x55", I17_fieldA(), R17(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p ^ 0x55", D17_fieldC(), R17(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p ^ 0x55", I17_fieldC(), R17(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p ^ 0x55", D17_data(), R17(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p ^ 0x55", I17_data(), R17(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p ^ 0x55", D17_func(), R17(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p ^ 0x55", I17_func(), R17(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p ^ 0x55", D17_type(), R17(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p ^ 0x55", I17_type(), R17(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p ^ 0x55", D17_other(), R17(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p ^ 0x55", I17_other(), R17(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p * 3", D18_fieldA(), R18(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p * 3", I18_fieldA(), R18(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p * 3", D18_fieldC(), R18(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p * 3", I18_fieldC(), R18(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p * 3", D18_data(), R18(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p * 3", I18_data(), R18(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p * 3", D18_func(), R18(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p * 3", I18_func(), R18(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p * 3", D18_type(), R18(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p * 3", I18_type(), R18(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p * 3", D18_other(), R18(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p * 3", I18_other(), R18(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p / 16", D19_fieldA(), R19(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p / 16", I19_fieldA(), R19(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p / 16", D19_fieldC(), R19(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p / 16", I19_fieldC(), R19(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p / 16", D19_data(), R19(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p / 16", I19_data(), R19(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p / 16", D19_func(), R19(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p / 16", I19_func(), R19(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p / 16", D19_type(), R19(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p / 16", I19_type(), R19(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p / 16", D19_other(), R19(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p / 16", I19_other(), R19(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p % 64", D20_fieldA(), R20(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p % 64", I20_fieldA(), R20(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p % 64", D20_fieldC(), R20(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p % 64", I20_fieldC(), R20(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p % 64", D20_data(), R20(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p % 64", I20_data(), R20(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p % 64", D20_func(), R20(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p % 64", I20_func(), R20(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p % 64", D20_type(), R20(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p % 64", I20_type(), R20(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p % 64", D20_other(), R20(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p % 64", I20_other(), R20(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)((ulong)p % 24)", D21_fieldA(), R21(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)((ulong)p % 24)", I21_fieldA(), R21(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)((ulong)p % 24)", D21_fieldC(), R21(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)((ulong)p % 24)", I21_fieldC(), R21(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)((ulong)p % 24)", D21_data(), R21(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)((ulong)p % 24)", I21_data(), R21(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)((ulong)p % 24)", D21_func(), R21(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)((ulong)p % 24)", I21_func(), R21(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)((ulong)p % 24)", D21_type(), R21(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)((ulong)p % 24)", I21_type(), R21(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)((ulong)p % 24)", D21_other(), R21(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)((ulong)p % 24)", I21_other(), R21(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p + 5", D22_fieldA(), R22(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p + 5", I22_fieldA(), R22(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p + 5", D22_fieldC(), R22(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p + 5", I22_fieldC(), R22(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p + 5", D22_data(), R22(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p + 5", I22_data(), R22(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p + 5", D22_func(), R22(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p + 5", I22_func(), R22(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p + 5", D22_type(), R22(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p + 5", I22_type(), R22(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p + 5", D22_other(), R22(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p + 5", I22_other(), R22(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p - 5", D23_fieldA(), R23(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p - 5", I23_fieldA(), R23(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p - 5", D23_fieldC(), R23(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p - 5", I23_fieldC(), R23(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p - 5", D23_data(), R23(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p - 5", I23_data(), R23(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p - 5", D23_func(), R23(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p - 5", I23_func(), R23(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p - 5", D23_type(), R23(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p - 5", I23_type(), R23(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p - 5", D23_other(), R23(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p - 5", I23_other(), R23(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p + (1L << 24)", D24_fieldA(), R24(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p + (1L << 24)", I24_fieldA(), R24(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p + (1L << 24)", D24_fieldC(), R24(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p + (1L << 24)", I24_fieldC(), R24(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p + (1L << 24)", D24_data(), R24(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p + (1L << 24)", I24_data(), R24(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p + (1L << 24)", D24_func(), R24(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p + (1L << 24)", I24_func(), R24(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p + (1L << 24)", D24_type(), R24(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p + (1L << 24)", I24_type(), R24(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p + (1L << 24)", D24_other(), R24(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p + (1L << 24)", I24_other(), R24(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p - (1L << 24)", D25_fieldA(), R25(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p - (1L << 24)", I25_fieldA(), R25(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p - (1L << 24)", D25_fieldC(), R25(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p - (1L << 24)", I25_fieldC(), R25(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p - (1L << 24)", D25_data(), R25(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p - (1L << 24)", I25_data(), R25(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p - (1L << 24)", D25_func(), R25(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p - (1L << 24)", I25_func(), R25(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p - (1L << 24)", D25_type(), R25(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p - (1L << 24)", I25_type(), R25(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p - (1L << 24)", D25_other(), R25(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p - (1L << 24)", I25_other(), R25(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p + (1L << 40)", D26_fieldA(), R26(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p + (1L << 40)", I26_fieldA(), R26(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p + (1L << 40)", D26_fieldC(), R26(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p + (1L << 40)", I26_fieldC(), R26(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p + (1L << 40)", D26_data(), R26(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p + (1L << 40)", I26_data(), R26(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p + (1L << 40)", D26_func(), R26(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p + (1L << 40)", I26_func(), R26(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p + (1L << 40)", D26_type(), R26(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p + (1L << 40)", I26_type(), R26(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p + (1L << 40)", D26_other(), R26(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p + (1L << 40)", I26_other(), R26(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p + 0x7FFFFFFF", D27_fieldA(), R27(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p + 0x7FFFFFFF", I27_fieldA(), R27(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p + 0x7FFFFFFF", D27_fieldC(), R27(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p + 0x7FFFFFFF", I27_fieldC(), R27(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p + 0x7FFFFFFF", D27_data(), R27(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p + 0x7FFFFFFF", I27_data(), R27(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p + 0x7FFFFFFF", D27_func(), R27(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p + 0x7FFFFFFF", I27_func(), R27(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p + 0x7FFFFFFF", D27_type(), R27(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p + 0x7FFFFFFF", I27_type(), R27(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p + 0x7FFFFFFF", D27_other(), R27(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p + 0x7FFFFFFF", I27_other(), R27(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (double)p", D28_fieldA(), R28(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (double)p", I28_fieldA(), R28(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (double)p", D28_fieldC(), R28(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (double)p", I28_fieldC(), R28(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (double)p", D28_data(), R28(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (double)p", I28_data(), R28(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (double)p", D28_func(), R28(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (double)p", I28_func(), R28(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (double)p", D28_type(), R28(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (double)p", I28_type(), R28(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (double)p", D28_other(), R28(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (double)p", I28_other(), R28(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (float)p", D29_fieldA(), R29(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (float)p", I29_fieldA(), R29(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (float)p", D29_fieldC(), R29(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (float)p", I29_fieldC(), R29(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (float)p", D29_data(), R29(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (float)p", I29_data(), R29(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (float)p", D29_func(), R29(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (float)p", I29_func(), R29(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (float)p", D29_type(), R29(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (float)p", I29_type(), R29(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (float)p", D29_other(), R29(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (float)p", I29_other(), R29(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (double)(ulong)p", D30_fieldA(), R30(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (double)(ulong)p", I30_fieldA(), R30(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (double)(ulong)p", D30_fieldC(), R30(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (double)(ulong)p", I30_fieldC(), R30(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (double)(ulong)p", D30_data(), R30(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (double)(ulong)p", I30_data(), R30(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (double)(ulong)p", D30_func(), R30(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (double)(ulong)p", I30_func(), R30(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (double)(ulong)p", D30_type(), R30(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (double)(ulong)p", I30_type(), R30(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (double)(ulong)p", D30_other(), R30(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (double)(ulong)p", I30_other(), R30(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p > 0 ? 1 : 2", D31_fieldA(), R31(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p > 0 ? 1 : 2", I31_fieldA(), R31(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p > 0 ? 1 : 2", D31_fieldC(), R31(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p > 0 ? 1 : 2", I31_fieldC(), R31(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p > 0 ? 1 : 2", D31_data(), R31(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p > 0 ? 1 : 2", I31_data(), R31(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p > 0 ? 1 : 2", D31_func(), R31(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p > 0 ? 1 : 2", I31_func(), R31(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p > 0 ? 1 : 2", D31_type(), R31(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p > 0 ? 1 : 2", I31_type(), R31(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p > 0 ? 1 : 2", D31_other(), R31(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p > 0 ? 1 : 2", I31_other(), R31(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p < 0 ? 1 : 2", D32_fieldA(), R32(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p < 0 ? 1 : 2", I32_fieldA(), R32(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p < 0 ? 1 : 2", D32_fieldC(), R32(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p < 0 ? 1 : 2", I32_fieldC(), R32(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p < 0 ? 1 : 2", D32_data(), R32(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p < 0 ? 1 : 2", I32_data(), R32(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p < 0 ? 1 : 2", D32_func(), R32(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p < 0 ? 1 : 2", I32_func(), R32(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p < 0 ? 1 : 2", D32_type(), R32(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p < 0 ? 1 : 2", I32_type(), R32(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p < 0 ? 1 : 2", D32_other(), R32(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p < 0 ? 1 : 2", I32_other(), R32(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (ulong)p > 0x5C3A000000000000UL ? 1 : 2", D33_fieldA(), R33(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (ulong)p > 0x5C3A000000000000UL ? 1 : 2", I33_fieldA(), R33(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (ulong)p > 0x5C3A000000000000UL ? 1 : 2", D33_fieldC(), R33(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (ulong)p > 0x5C3A000000000000UL ? 1 : 2", I33_fieldC(), R33(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (ulong)p > 0x5C3A000000000000UL ? 1 : 2", D33_data(), R33(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (ulong)p > 0x5C3A000000000000UL ? 1 : 2", I33_data(), R33(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (ulong)p > 0x5C3A000000000000UL ? 1 : 2", D33_func(), R33(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (ulong)p > 0x5C3A000000000000UL ? 1 : 2", I33_func(), R33(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (ulong)p > 0x5C3A000000000000UL ? 1 : 2", D33_type(), R33(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (ulong)p > 0x5C3A000000000000UL ? 1 : 2", I33_type(), R33(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (ulong)p > 0x5C3A000000000000UL ? 1 : 2", D33_other(), R33(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (ulong)p > 0x5C3A000000000000UL ? 1 : 2", I33_other(), R33(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p > 0x10000 ? 1 : 2", D34_fieldA(), R34(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p > 0x10000 ? 1 : 2", I34_fieldA(), R34(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p > 0x10000 ? 1 : 2", D34_fieldC(), R34(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p > 0x10000 ? 1 : 2", I34_fieldC(), R34(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p > 0x10000 ? 1 : 2", D34_data(), R34(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p > 0x10000 ? 1 : 2", I34_data(), R34(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p > 0x10000 ? 1 : 2", D34_func(), R34(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p > 0x10000 ? 1 : 2", I34_func(), R34(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p > 0x10000 ? 1 : 2", D34_type(), R34(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p > 0x10000 ? 1 : 2", I34_type(), R34(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p > 0x10000 ? 1 : 2", D34_other(), R34(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p > 0x10000 ? 1 : 2", I34_other(), R34(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p == 0 ? 1 : 2", D35_fieldA(), R35(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p == 0 ? 1 : 2", I35_fieldA(), R35(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p == 0 ? 1 : 2", D35_fieldC(), R35(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p == 0 ? 1 : 2", I35_fieldC(), R35(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p == 0 ? 1 : 2", D35_data(), R35(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p == 0 ? 1 : 2", I35_data(), R35(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p == 0 ? 1 : 2", D35_func(), R35(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p == 0 ? 1 : 2", I35_func(), R35(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p == 0 ? 1 : 2", D35_type(), R35(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p == 0 ? 1 : 2", I35_type(), R35(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p == 0 ? 1 : 2", D35_other(), R35(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p == 0 ? 1 : 2", I35_other(), R35(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (int)p == 0 ? 1 : 2", D36_fieldA(), R36(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (int)p == 0 ? 1 : 2", I36_fieldA(), R36(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (int)p == 0 ? 1 : 2", D36_fieldC(), R36(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (int)p == 0 ? 1 : 2", I36_fieldC(), R36(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (int)p == 0 ? 1 : 2", D36_data(), R36(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (int)p == 0 ? 1 : 2", I36_data(), R36(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (int)p == 0 ? 1 : 2", D36_func(), R36(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (int)p == 0 ? 1 : 2", I36_func(), R36(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (int)p == 0 ? 1 : 2", D36_type(), R36(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (int)p == 0 ? 1 : 2", I36_type(), R36(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (int)p == 0 ? 1 : 2", D36_other(), R36(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (int)p == 0 ? 1 : 2", I36_other(), R36(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p & 3) == 0 ? 1 : 2", D37_fieldA(), R37(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p & 3) == 0 ? 1 : 2", I37_fieldA(), R37(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p & 3) == 0 ? 1 : 2", D37_fieldC(), R37(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p & 3) == 0 ? 1 : 2", I37_fieldC(), R37(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p & 3) == 0 ? 1 : 2", D37_data(), R37(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p & 3) == 0 ? 1 : 2", I37_data(), R37(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p & 3) == 0 ? 1 : 2", D37_func(), R37(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p & 3) == 0 ? 1 : 2", I37_func(), R37(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p & 3) == 0 ? 1 : 2", D37_type(), R37(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p & 3) == 0 ? 1 : 2", I37_type(), R37(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p & 3) == 0 ? 1 : 2", D37_other(), R37(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p & 3) == 0 ? 1 : 2", I37_other(), R37(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p & 8) != 0 ? 1 : 2", D38_fieldA(), R38(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p & 8) != 0 ? 1 : 2", I38_fieldA(), R38(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p & 8) != 0 ? 1 : 2", D38_fieldC(), R38(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p & 8) != 0 ? 1 : 2", I38_fieldC(), R38(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p & 8) != 0 ? 1 : 2", D38_data(), R38(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p & 8) != 0 ? 1 : 2", I38_data(), R38(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p & 8) != 0 ? 1 : 2", D38_func(), R38(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p & 8) != 0 ? 1 : 2", I38_func(), R38(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p & 8) != 0 ? 1 : 2", D38_type(), R38(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p & 8) != 0 ? 1 : 2", I38_type(), R38(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p & 8) != 0 ? 1 : 2", D38_other(), R38(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p & 8) != 0 ? 1 : 2", I38_other(), R38(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (uint)p > 0x7FFFFFFFu ? 1 : 2", D39_fieldA(), R39(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (uint)p > 0x7FFFFFFFu ? 1 : 2", I39_fieldA(), R39(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (uint)p > 0x7FFFFFFFu ? 1 : 2", D39_fieldC(), R39(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (uint)p > 0x7FFFFFFFu ? 1 : 2", I39_fieldC(), R39(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (uint)p > 0x7FFFFFFFu ? 1 : 2", D39_data(), R39(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (uint)p > 0x7FFFFFFFu ? 1 : 2", I39_data(), R39(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (uint)p > 0x7FFFFFFFu ? 1 : 2", D39_func(), R39(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (uint)p > 0x7FFFFFFFu ? 1 : 2", I39_func(), R39(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (uint)p > 0x7FFFFFFFu ? 1 : 2", D39_type(), R39(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (uint)p > 0x7FFFFFFFu ? 1 : 2", I39_type(), R39(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (uint)p > 0x7FFFFFFFu ? 1 : 2", D39_other(), R39(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (uint)p > 0x7FFFFFFFu ? 1 : 2", I39_other(), R39(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA BitOperations.PopCount((ulong)p)", D40_fieldA(), R40(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA BitOperations.PopCount((ulong)p)", I40_fieldA(), R40(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC BitOperations.PopCount((ulong)p)", D40_fieldC(), R40(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC BitOperations.PopCount((ulong)p)", I40_fieldC(), R40(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data BitOperations.PopCount((ulong)p)", D40_data(), R40(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data BitOperations.PopCount((ulong)p)", I40_data(), R40(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func BitOperations.PopCount((ulong)p)", D40_func(), R40(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func BitOperations.PopCount((ulong)p)", I40_func(), R40(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type BitOperations.PopCount((ulong)p)", D40_type(), R40(Hide(typeof(S).TypeHandle.Value))); Check("inlined type BitOperations.PopCount((ulong)p)", I40_type(), R40(Hide(typeof(S).TypeHandle.Value)));
Check("direct other BitOperations.PopCount((ulong)p)", D40_other(), R40(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other BitOperations.PopCount((ulong)p)", I40_other(), R40(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA BitOperations.LeadingZeroCount((ulong)p)", D41_fieldA(), R41(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA BitOperations.LeadingZeroCount((ulong)p)", I41_fieldA(), R41(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC BitOperations.LeadingZeroCount((ulong)p)", D41_fieldC(), R41(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC BitOperations.LeadingZeroCount((ulong)p)", I41_fieldC(), R41(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data BitOperations.LeadingZeroCount((ulong)p)", D41_data(), R41(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data BitOperations.LeadingZeroCount((ulong)p)", I41_data(), R41(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func BitOperations.LeadingZeroCount((ulong)p)", D41_func(), R41(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func BitOperations.LeadingZeroCount((ulong)p)", I41_func(), R41(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type BitOperations.LeadingZeroCount((ulong)p)", D41_type(), R41(Hide(typeof(S).TypeHandle.Value))); Check("inlined type BitOperations.LeadingZeroCount((ulong)p)", I41_type(), R41(Hide(typeof(S).TypeHandle.Value)));
Check("direct other BitOperations.LeadingZeroCount((ulong)p)", D41_other(), R41(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other BitOperations.LeadingZeroCount((ulong)p)", I41_other(), R41(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA BitOperations.TrailingZeroCount(p)", D42_fieldA(), R42(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA BitOperations.TrailingZeroCount(p)", I42_fieldA(), R42(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC BitOperations.TrailingZeroCount(p)", D42_fieldC(), R42(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC BitOperations.TrailingZeroCount(p)", I42_fieldC(), R42(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data BitOperations.TrailingZeroCount(p)", D42_data(), R42(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data BitOperations.TrailingZeroCount(p)", I42_data(), R42(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func BitOperations.TrailingZeroCount(p)", D42_func(), R42(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func BitOperations.TrailingZeroCount(p)", I42_func(), R42(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type BitOperations.TrailingZeroCount(p)", D42_type(), R42(Hide(typeof(S).TypeHandle.Value))); Check("inlined type BitOperations.TrailingZeroCount(p)", I42_type(), R42(Hide(typeof(S).TypeHandle.Value)));
Check("direct other BitOperations.TrailingZeroCount(p)", D42_other(), R42(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other BitOperations.TrailingZeroCount(p)", I42_other(), R42(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)BitOperations.RotateLeft((ulong)p, 13)", D43_fieldA(), R43(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)BitOperations.RotateLeft((ulong)p, 13)", I43_fieldA(), R43(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)BitOperations.RotateLeft((ulong)p, 13)", D43_fieldC(), R43(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)BitOperations.RotateLeft((ulong)p, 13)", I43_fieldC(), R43(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)BitOperations.RotateLeft((ulong)p, 13)", D43_data(), R43(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)BitOperations.RotateLeft((ulong)p, 13)", I43_data(), R43(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)BitOperations.RotateLeft((ulong)p, 13)", D43_func(), R43(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)BitOperations.RotateLeft((ulong)p, 13)", I43_func(), R43(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)BitOperations.RotateLeft((ulong)p, 13)", D43_type(), R43(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)BitOperations.RotateLeft((ulong)p, 13)", I43_type(), R43(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)BitOperations.RotateLeft((ulong)p, 13)", D43_other(), R43(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)BitOperations.RotateLeft((ulong)p, 13)", I43_other(), R43(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA BinaryPrimitives.ReverseEndianness((long)p)", D44_fieldA(), R44(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA BinaryPrimitives.ReverseEndianness((long)p)", I44_fieldA(), R44(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC BinaryPrimitives.ReverseEndianness((long)p)", D44_fieldC(), R44(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC BinaryPrimitives.ReverseEndianness((long)p)", I44_fieldC(), R44(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data BinaryPrimitives.ReverseEndianness((long)p)", D44_data(), R44(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data BinaryPrimitives.ReverseEndianness((long)p)", I44_data(), R44(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func BinaryPrimitives.ReverseEndianness((long)p)", D44_func(), R44(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func BinaryPrimitives.ReverseEndianness((long)p)", I44_func(), R44(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type BinaryPrimitives.ReverseEndianness((long)p)", D44_type(), R44(Hide(typeof(S).TypeHandle.Value))); Check("inlined type BinaryPrimitives.ReverseEndianness((long)p)", I44_type(), R44(Hide(typeof(S).TypeHandle.Value)));
Check("direct other BinaryPrimitives.ReverseEndianness((long)p)", D44_other(), R44(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other BinaryPrimitives.ReverseEndianness((long)p)", I44_other(), R44(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", D45_fieldA(), R45(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", I45_fieldA(), R45(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", D45_fieldC(), R45(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", I45_fieldC(), R45(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", D45_data(), R45(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", I45_data(), R45(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", D45_func(), R45(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", I45_func(), R45(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", D45_type(), R45(Hide(typeof(S).TypeHandle.Value))); Check("inlined type BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", I45_type(), R45(Hide(typeof(S).TypeHandle.Value)));
Check("direct other BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", D45_other(), R45(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other BitConverter.Int64BitsToDouble(p) == 0 ? 1 : 2", I45_other(), R45(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (int)(p >> 32) + (int)p", D46_fieldA(), R46(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (int)(p >> 32) + (int)p", I46_fieldA(), R46(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (int)(p >> 32) + (int)p", D46_fieldC(), R46(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (int)(p >> 32) + (int)p", I46_fieldC(), R46(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (int)(p >> 32) + (int)p", D46_data(), R46(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (int)(p >> 32) + (int)p", I46_data(), R46(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (int)(p >> 32) + (int)p", D46_func(), R46(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (int)(p >> 32) + (int)p", I46_func(), R46(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (int)(p >> 32) + (int)p", D46_type(), R46(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (int)(p >> 32) + (int)p", I46_type(), R46(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (int)(p >> 32) + (int)p", D46_other(), R46(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (int)(p >> 32) + (int)p", I46_other(), R46(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p - (nint)Unsafe.AsPointer(ref S.a))", D47_fieldA(), R47(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p - (nint)Unsafe.AsPointer(ref S.a))", I47_fieldA(), R47(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p - (nint)Unsafe.AsPointer(ref S.a))", D47_fieldC(), R47(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p - (nint)Unsafe.AsPointer(ref S.a))", I47_fieldC(), R47(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p - (nint)Unsafe.AsPointer(ref S.a))", D47_data(), R47(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p - (nint)Unsafe.AsPointer(ref S.a))", I47_data(), R47(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p - (nint)Unsafe.AsPointer(ref S.a))", D47_func(), R47(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p - (nint)Unsafe.AsPointer(ref S.a))", I47_func(), R47(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p - (nint)Unsafe.AsPointer(ref S.a))", D47_type(), R47(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p - (nint)Unsafe.AsPointer(ref S.a))", I47_type(), R47(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p - (nint)Unsafe.AsPointer(ref S.a))", D47_other(), R47(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p - (nint)Unsafe.AsPointer(ref S.a))", I47_other(), R47(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA ((nint)Unsafe.AsPointer(ref S.a) - p)", D48_fieldA(), R48(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA ((nint)Unsafe.AsPointer(ref S.a) - p)", I48_fieldA(), R48(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC ((nint)Unsafe.AsPointer(ref S.a) - p)", D48_fieldC(), R48(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC ((nint)Unsafe.AsPointer(ref S.a) - p)", I48_fieldC(), R48(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data ((nint)Unsafe.AsPointer(ref S.a) - p)", D48_data(), R48(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data ((nint)Unsafe.AsPointer(ref S.a) - p)", I48_data(), R48(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func ((nint)Unsafe.AsPointer(ref S.a) - p)", D48_func(), R48(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func ((nint)Unsafe.AsPointer(ref S.a) - p)", I48_func(), R48(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type ((nint)Unsafe.AsPointer(ref S.a) - p)", D48_type(), R48(Hide(typeof(S).TypeHandle.Value))); Check("inlined type ((nint)Unsafe.AsPointer(ref S.a) - p)", I48_type(), R48(Hide(typeof(S).TypeHandle.Value)));
Check("direct other ((nint)Unsafe.AsPointer(ref S.a) - p)", D48_other(), R48(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other ((nint)Unsafe.AsPointer(ref S.a) - p)", I48_other(), R48(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D49_fieldA(), R49(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I49_fieldA(), R49(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D49_fieldC(), R49(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I49_fieldC(), R49(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D49_data(), R49(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I49_data(), R49(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D49_func(), R49(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I49_func(), R49(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D49_type(), R49(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I49_type(), R49(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D49_other(), R49(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p < (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I49_other(), R49(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D50_fieldA(), R50(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I50_fieldA(), R50(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D50_fieldC(), R50(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I50_fieldC(), R50(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D50_data(), R50(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I50_data(), R50(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D50_func(), R50(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I50_func(), R50(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D50_type(), R50(Hide(typeof(S).TypeHandle.Value))); Check("inlined type ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I50_type(), R50(Hide(typeof(S).TypeHandle.Value)));
Check("direct other ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D50_other(), R50(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other ((ulong)p >= (ulong)(nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I50_other(), R50(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D51_fieldA(), R51(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I51_fieldA(), R51(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D51_fieldC(), R51(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I51_fieldC(), R51(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D51_data(), R51(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I51_data(), R51(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D51_func(), R51(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I51_func(), R51(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D51_type(), R51(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I51_type(), R51(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", D51_other(), R51(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p == (nint)Unsafe.AsPointer(ref S.a) ? 1 : 2)", I51_other(), R51(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Math.Max(p, 0x12345678)", D52_fieldA(), R52(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Math.Max(p, 0x12345678)", I52_fieldA(), R52(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Math.Max(p, 0x12345678)", D52_fieldC(), R52(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Math.Max(p, 0x12345678)", I52_fieldC(), R52(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Math.Max(p, 0x12345678)", D52_data(), R52(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Math.Max(p, 0x12345678)", I52_data(), R52(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Math.Max(p, 0x12345678)", D52_func(), R52(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Math.Max(p, 0x12345678)", I52_func(), R52(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Math.Max(p, 0x12345678)", D52_type(), R52(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Math.Max(p, 0x12345678)", I52_type(), R52(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Math.Max(p, 0x12345678)", D52_other(), R52(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Math.Max(p, 0x12345678)", I52_other(), R52(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", D53_fieldA(), R53(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", I53_fieldA(), R53(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", D53_fieldC(), R53(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", I53_fieldC(), R53(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", D53_data(), R53(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", I53_data(), R53(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", D53_func(), R53(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", I53_func(), R53(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", D53_type(), R53(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", I53_type(), R53(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", D53_other(), R53(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Math.Min(p, (long)(nint)Unsafe.AsPointer(ref S.c))", I53_other(), R53(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (int)((nuint)p % 32) / 4", D54_fieldA(), R54(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (int)((nuint)p % 32) / 4", I54_fieldA(), R54(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (int)((nuint)p % 32) / 4", D54_fieldC(), R54(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (int)((nuint)p % 32) / 4", I54_fieldC(), R54(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (int)((nuint)p % 32) / 4", D54_data(), R54(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (int)((nuint)p % 32) / 4", I54_data(), R54(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (int)((nuint)p % 32) / 4", D54_func(), R54(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (int)((nuint)p % 32) / 4", I54_func(), R54(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (int)((nuint)p % 32) / 4", D54_type(), R54(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (int)((nuint)p % 32) / 4", I54_type(), R54(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (int)((nuint)p % 32) / 4", D54_other(), R54(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (int)((nuint)p % 32) / 4", I54_other(), R54(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA unchecked((int)p * 31 + (int)(p >> 32))", D55_fieldA(), R55(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA unchecked((int)p * 31 + (int)(p >> 32))", I55_fieldA(), R55(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC unchecked((int)p * 31 + (int)(p >> 32))", D55_fieldC(), R55(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC unchecked((int)p * 31 + (int)(p >> 32))", I55_fieldC(), R55(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data unchecked((int)p * 31 + (int)(p >> 32))", D55_data(), R55(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data unchecked((int)p * 31 + (int)(p >> 32))", I55_data(), R55(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func unchecked((int)p * 31 + (int)(p >> 32))", D55_func(), R55(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func unchecked((int)p * 31 + (int)(p >> 32))", I55_func(), R55(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type unchecked((int)p * 31 + (int)(p >> 32))", D55_type(), R55(Hide(typeof(S).TypeHandle.Value))); Check("inlined type unchecked((int)p * 31 + (int)(p >> 32))", I55_type(), R55(Hide(typeof(S).TypeHandle.Value)));
Check("direct other unchecked((int)p * 31 + (int)(p >> 32))", D55_other(), R55(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other unchecked((int)p * 31 + (int)(p >> 32))", I55_other(), R55(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", D56_fieldA(), R56(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", I56_fieldA(), R56(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", D56_fieldC(), R56(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", I56_fieldC(), R56(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", D56_data(), R56(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", I56_data(), R56(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", D56_func(), R56(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", I56_func(), R56(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", D56_type(), R56(Hide(typeof(S).TypeHandle.Value))); Check("inlined type HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", I56_type(), R56(Hide(typeof(S).TypeHandle.Value)));
Check("direct other HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", D56_other(), R56(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other HashCode.Combine((int)p)==HashCode.Combine((int)p)?1:2", I56_other(), R56(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA *(byte*)&p", D57_fieldA(), R57(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA *(byte*)&p", I57_fieldA(), R57(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC *(byte*)&p", D57_fieldC(), R57(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC *(byte*)&p", I57_fieldC(), R57(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data *(byte*)&p", D57_data(), R57(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data *(byte*)&p", I57_data(), R57(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func *(byte*)&p", D57_func(), R57(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func *(byte*)&p", I57_func(), R57(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type *(byte*)&p", D57_type(), R57(Hide(typeof(S).TypeHandle.Value))); Check("inlined type *(byte*)&p", I57_type(), R57(Hide(typeof(S).TypeHandle.Value)));
Check("direct other *(byte*)&p", D57_other(), R57(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other *(byte*)&p", I57_other(), R57(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA ((int*)&p)[1]", D58_fieldA(), R58(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA ((int*)&p)[1]", I58_fieldA(), R58(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC ((int*)&p)[1]", D58_fieldC(), R58(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC ((int*)&p)[1]", I58_fieldC(), R58(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data ((int*)&p)[1]", D58_data(), R58(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data ((int*)&p)[1]", I58_data(), R58(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func ((int*)&p)[1]", D58_func(), R58(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func ((int*)&p)[1]", I58_func(), R58(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type ((int*)&p)[1]", D58_type(), R58(Hide(typeof(S).TypeHandle.Value))); Check("inlined type ((int*)&p)[1]", I58_type(), R58(Hide(typeof(S).TypeHandle.Value)));
Check("direct other ((int*)&p)[1]", D58_other(), R58(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other ((int*)&p)[1]", I58_other(), R58(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", D59_fieldA(), R59(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", I59_fieldA(), R59(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", D59_fieldC(), R59(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", I59_fieldC(), R59(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", D59_data(), R59(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", I59_data(), R59(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", D59_func(), R59(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", I59_func(), R59(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", D59_type(), R59(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", I59_type(), R59(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", D59_other(), R59(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (Vector128.Create(p) ^ Vector128.Create(5L)).GetElement(1)", I59_other(), R59(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", D60_fieldA(), R60(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", I60_fieldA(), R60(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", D60_fieldC(), R60(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", I60_fieldC(), R60(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", D60_data(), R60(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", I60_data(), R60(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", D60_func(), R60(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", I60_func(), R60(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", D60_type(), R60(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", I60_type(), R60(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", D60_other(), R60(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (Vector128.CreateScalar(p) + Vector128.CreateScalar(1L)).ToScalar()", I60_other(), R60(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.Create((int)p).AsInt64().GetElement(1)", D61_fieldA(), R61(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.Create((int)p).AsInt64().GetElement(1)", I61_fieldA(), R61(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.Create((int)p).AsInt64().GetElement(1)", D61_fieldC(), R61(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.Create((int)p).AsInt64().GetElement(1)", I61_fieldC(), R61(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.Create((int)p).AsInt64().GetElement(1)", D61_data(), R61(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.Create((int)p).AsInt64().GetElement(1)", I61_data(), R61(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.Create((int)p).AsInt64().GetElement(1)", D61_func(), R61(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.Create((int)p).AsInt64().GetElement(1)", I61_func(), R61(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.Create((int)p).AsInt64().GetElement(1)", D61_type(), R61(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.Create((int)p).AsInt64().GetElement(1)", I61_type(), R61(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.Create((int)p).AsInt64().GetElement(1)", D61_other(), R61(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.Create((int)p).AsInt64().GetElement(1)", I61_other(), R61(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.Create(p).AsInt32().GetElement(3)", D62_fieldA(), R62(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.Create(p).AsInt32().GetElement(3)", I62_fieldA(), R62(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.Create(p).AsInt32().GetElement(3)", D62_fieldC(), R62(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.Create(p).AsInt32().GetElement(3)", I62_fieldC(), R62(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.Create(p).AsInt32().GetElement(3)", D62_data(), R62(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.Create(p).AsInt32().GetElement(3)", I62_data(), R62(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.Create(p).AsInt32().GetElement(3)", D62_func(), R62(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.Create(p).AsInt32().GetElement(3)", I62_func(), R62(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.Create(p).AsInt32().GetElement(3)", D62_type(), R62(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.Create(p).AsInt32().GetElement(3)", I62_type(), R62(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.Create(p).AsInt32().GetElement(3)", D62_other(), R62(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.Create(p).AsInt32().GetElement(3)", I62_other(), R62(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (~Vector128.Create(p)).GetElement(0)", D63_fieldA(), R63(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (~Vector128.Create(p)).GetElement(0)", I63_fieldA(), R63(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (~Vector128.Create(p)).GetElement(0)", D63_fieldC(), R63(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (~Vector128.Create(p)).GetElement(0)", I63_fieldC(), R63(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (~Vector128.Create(p)).GetElement(0)", D63_data(), R63(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (~Vector128.Create(p)).GetElement(0)", I63_data(), R63(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (~Vector128.Create(p)).GetElement(0)", D63_func(), R63(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (~Vector128.Create(p)).GetElement(0)", I63_func(), R63(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (~Vector128.Create(p)).GetElement(0)", D63_type(), R63(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (~Vector128.Create(p)).GetElement(0)", I63_type(), R63(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (~Vector128.Create(p)).GetElement(0)", D63_other(), R63(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (~Vector128.Create(p)).GetElement(0)", I63_other(), R63(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (Vector128.Create(p) >> 7).GetElement(0)", D64_fieldA(), R64(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (Vector128.Create(p) >> 7).GetElement(0)", I64_fieldA(), R64(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (Vector128.Create(p) >> 7).GetElement(0)", D64_fieldC(), R64(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (Vector128.Create(p) >> 7).GetElement(0)", I64_fieldC(), R64(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (Vector128.Create(p) >> 7).GetElement(0)", D64_data(), R64(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (Vector128.Create(p) >> 7).GetElement(0)", I64_data(), R64(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (Vector128.Create(p) >> 7).GetElement(0)", D64_func(), R64(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (Vector128.Create(p) >> 7).GetElement(0)", I64_func(), R64(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (Vector128.Create(p) >> 7).GetElement(0)", D64_type(), R64(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (Vector128.Create(p) >> 7).GetElement(0)", I64_type(), R64(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (Vector128.Create(p) >> 7).GetElement(0)", D64_other(), R64(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (Vector128.Create(p) >> 7).GetElement(0)", I64_other(), R64(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.Create(p).AsByte().ExtractMostSignificantBits()", D65_fieldA(), R65(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.Create(p).AsByte().ExtractMostSignificantBits()", I65_fieldA(), R65(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.Create(p).AsByte().ExtractMostSignificantBits()", D65_fieldC(), R65(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.Create(p).AsByte().ExtractMostSignificantBits()", I65_fieldC(), R65(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.Create(p).AsByte().ExtractMostSignificantBits()", D65_data(), R65(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.Create(p).AsByte().ExtractMostSignificantBits()", I65_data(), R65(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.Create(p).AsByte().ExtractMostSignificantBits()", D65_func(), R65(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.Create(p).AsByte().ExtractMostSignificantBits()", I65_func(), R65(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.Create(p).AsByte().ExtractMostSignificantBits()", D65_type(), R65(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.Create(p).AsByte().ExtractMostSignificantBits()", I65_type(), R65(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.Create(p).AsByte().ExtractMostSignificantBits()", D65_other(), R65(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.Create(p).AsByte().ExtractMostSignificantBits()", I65_other(), R65(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.Create(p, p + 1).GetElement(1)", D66_fieldA(), R66(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.Create(p, p + 1).GetElement(1)", I66_fieldA(), R66(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.Create(p, p + 1).GetElement(1)", D66_fieldC(), R66(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.Create(p, p + 1).GetElement(1)", I66_fieldC(), R66(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.Create(p, p + 1).GetElement(1)", D66_data(), R66(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.Create(p, p + 1).GetElement(1)", I66_data(), R66(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.Create(p, p + 1).GetElement(1)", D66_func(), R66(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.Create(p, p + 1).GetElement(1)", I66_func(), R66(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.Create(p, p + 1).GetElement(1)", D66_type(), R66(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.Create(p, p + 1).GetElement(1)", I66_type(), R66(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.Create(p, p + 1).GetElement(1)", D66_other(), R66(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.Create(p, p + 1).GetElement(1)", I66_other(), R66(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", D67_fieldA(), R67(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", I67_fieldA(), R67(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", D67_fieldC(), R67(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", I67_fieldC(), R67(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", D67_data(), R67(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", I67_data(), R67(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", D67_func(), R67(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", I67_func(), R67(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", D67_type(), R67(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", I67_type(), R67(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", D67_other(), R67(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (Vector128.Create(p).AsInt16() * (short)3).AsInt64().GetElement(0)", I67_other(), R67(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", D68_fieldA(), R68(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", I68_fieldA(), R68(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", D68_fieldC(), R68(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", I68_fieldC(), R68(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", D68_data(), R68(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", I68_data(), R68(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", D68_func(), R68(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", I68_func(), R68(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", D68_type(), R68(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", I68_type(), R68(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", D68_other(), R68(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.EqualsAll(Vector128.Create(p), Vector128.Create((long)(nint)Unsafe.AsPointer(ref S.a))) ? 1 : 2", I68_other(), R68(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector64.Create(p).AsInt32().GetElement(0)", D69_fieldA(), R69(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector64.Create(p).AsInt32().GetElement(0)", I69_fieldA(), R69(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector64.Create(p).AsInt32().GetElement(0)", D69_fieldC(), R69(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector64.Create(p).AsInt32().GetElement(0)", I69_fieldC(), R69(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector64.Create(p).AsInt32().GetElement(0)", D69_data(), R69(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector64.Create(p).AsInt32().GetElement(0)", I69_data(), R69(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector64.Create(p).AsInt32().GetElement(0)", D69_func(), R69(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector64.Create(p).AsInt32().GetElement(0)", I69_func(), R69(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector64.Create(p).AsInt32().GetElement(0)", D69_type(), R69(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector64.Create(p).AsInt32().GetElement(0)", I69_type(), R69(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector64.Create(p).AsInt32().GetElement(0)", D69_other(), R69(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector64.Create(p).AsInt32().GetElement(0)", I69_other(), R69(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector256.Create(p).AsInt32().GetElement(6)", D70_fieldA(), R70(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector256.Create(p).AsInt32().GetElement(6)", I70_fieldA(), R70(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector256.Create(p).AsInt32().GetElement(6)", D70_fieldC(), R70(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector256.Create(p).AsInt32().GetElement(6)", I70_fieldC(), R70(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector256.Create(p).AsInt32().GetElement(6)", D70_data(), R70(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector256.Create(p).AsInt32().GetElement(6)", I70_data(), R70(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector256.Create(p).AsInt32().GetElement(6)", D70_func(), R70(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector256.Create(p).AsInt32().GetElement(6)", I70_func(), R70(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector256.Create(p).AsInt32().GetElement(6)", D70_type(), R70(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector256.Create(p).AsInt32().GetElement(6)", I70_type(), R70(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector256.Create(p).AsInt32().GetElement(6)", D70_other(), R70(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector256.Create(p).AsInt32().GetElement(6)", I70_other(), R70(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.Sum(Vector128.Create(p).AsInt32())", D71_fieldA(), R71(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.Sum(Vector128.Create(p).AsInt32())", I71_fieldA(), R71(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.Sum(Vector128.Create(p).AsInt32())", D71_fieldC(), R71(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.Sum(Vector128.Create(p).AsInt32())", I71_fieldC(), R71(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.Sum(Vector128.Create(p).AsInt32())", D71_data(), R71(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.Sum(Vector128.Create(p).AsInt32())", I71_data(), R71(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.Sum(Vector128.Create(p).AsInt32())", D71_func(), R71(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.Sum(Vector128.Create(p).AsInt32())", I71_func(), R71(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.Sum(Vector128.Create(p).AsInt32())", D71_type(), R71(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.Sum(Vector128.Create(p).AsInt32())", I71_type(), R71(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.Sum(Vector128.Create(p).AsInt32())", D71_other(), R71(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.Sum(Vector128.Create(p).AsInt32())", I71_other(), R71(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Vector128.Create(5, p).AsInt32().GetElement(2)", D72_fieldA(), R72(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Vector128.Create(5, p).AsInt32().GetElement(2)", I72_fieldA(), R72(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Vector128.Create(5, p).AsInt32().GetElement(2)", D72_fieldC(), R72(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Vector128.Create(5, p).AsInt32().GetElement(2)", I72_fieldC(), R72(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Vector128.Create(5, p).AsInt32().GetElement(2)", D72_data(), R72(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Vector128.Create(5, p).AsInt32().GetElement(2)", I72_data(), R72(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Vector128.Create(5, p).AsInt32().GetElement(2)", D72_func(), R72(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Vector128.Create(5, p).AsInt32().GetElement(2)", I72_func(), R72(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Vector128.Create(5, p).AsInt32().GetElement(2)", D72_type(), R72(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Vector128.Create(5, p).AsInt32().GetElement(2)", I72_type(), R72(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Vector128.Create(5, p).AsInt32().GetElement(2)", D72_other(), R72(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Vector128.Create(5, p).AsInt32().GetElement(2)", I72_other(), R72(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", D73_fieldA(), R73(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", I73_fieldA(), R73(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", D73_fieldC(), R73(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", I73_fieldC(), R73(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", D73_data(), R73(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", I73_data(), R73(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", D73_func(), R73(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", I73_func(), R73(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", D73_type(), R73(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", I73_type(), R73(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", D73_other(), R73(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (int)Vector128.Create(p).AsUInt32().GetElement(0) >> 4", I73_other(), R73(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA BitOperations.Log2((ulong)p)", D74_fieldA(), R74(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA BitOperations.Log2((ulong)p)", I74_fieldA(), R74(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC BitOperations.Log2((ulong)p)", D74_fieldC(), R74(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC BitOperations.Log2((ulong)p)", I74_fieldC(), R74(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data BitOperations.Log2((ulong)p)", D74_data(), R74(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data BitOperations.Log2((ulong)p)", I74_data(), R74(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func BitOperations.Log2((ulong)p)", D74_func(), R74(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func BitOperations.Log2((ulong)p)", I74_func(), R74(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type BitOperations.Log2((ulong)p)", D74_type(), R74(Hide(typeof(S).TypeHandle.Value))); Check("inlined type BitOperations.Log2((ulong)p)", I74_type(), R74(Hide(typeof(S).TypeHandle.Value)));
Check("direct other BitOperations.Log2((ulong)p)", D74_other(), R74(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other BitOperations.Log2((ulong)p)", I74_other(), R74(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Math.Abs(p)", D75_fieldA(), R75(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Math.Abs(p)", I75_fieldA(), R75(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Math.Abs(p)", D75_fieldC(), R75(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Math.Abs(p)", I75_fieldC(), R75(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Math.Abs(p)", D75_data(), R75(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Math.Abs(p)", I75_data(), R75(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Math.Abs(p)", D75_func(), R75(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Math.Abs(p)", I75_func(), R75(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Math.Abs(p)", D75_type(), R75(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Math.Abs(p)", I75_type(), R75(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Math.Abs(p)", D75_other(), R75(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Math.Abs(p)", I75_other(), R75(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Math.Clamp(p, 0L, 1000L)", D76_fieldA(), R76(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Math.Clamp(p, 0L, 1000L)", I76_fieldA(), R76(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Math.Clamp(p, 0L, 1000L)", D76_fieldC(), R76(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Math.Clamp(p, 0L, 1000L)", I76_fieldC(), R76(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Math.Clamp(p, 0L, 1000L)", D76_data(), R76(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Math.Clamp(p, 0L, 1000L)", I76_data(), R76(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Math.Clamp(p, 0L, 1000L)", D76_func(), R76(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Math.Clamp(p, 0L, 1000L)", I76_func(), R76(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Math.Clamp(p, 0L, 1000L)", D76_type(), R76(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Math.Clamp(p, 0L, 1000L)", I76_type(), R76(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Math.Clamp(p, 0L, 1000L)", D76_other(), R76(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Math.Clamp(p, 0L, 1000L)", I76_other(), R76(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)Math.BigMul((uint)p, 3u)", D77_fieldA(), R77(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)Math.BigMul((uint)p, 3u)", I77_fieldA(), R77(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)Math.BigMul((uint)p, 3u)", D77_fieldC(), R77(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)Math.BigMul((uint)p, 3u)", I77_fieldC(), R77(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)Math.BigMul((uint)p, 3u)", D77_data(), R77(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)Math.BigMul((uint)p, 3u)", I77_data(), R77(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)Math.BigMul((uint)p, 3u)", D77_func(), R77(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)Math.BigMul((uint)p, 3u)", I77_func(), R77(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)Math.BigMul((uint)p, 3u)", D77_type(), R77(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)Math.BigMul((uint)p, 3u)", I77_type(), R77(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)Math.BigMul((uint)p, 3u)", D77_other(), R77(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)Math.BigMul((uint)p, 3u)", I77_other(), R77(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA Math.Sign(p)", D78_fieldA(), R78(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA Math.Sign(p)", I78_fieldA(), R78(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC Math.Sign(p)", D78_fieldC(), R78(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC Math.Sign(p)", I78_fieldC(), R78(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data Math.Sign(p)", D78_data(), R78(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data Math.Sign(p)", I78_data(), R78(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func Math.Sign(p)", D78_func(), R78(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func Math.Sign(p)", I78_func(), R78(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type Math.Sign(p)", D78_type(), R78(Hide(typeof(S).TypeHandle.Value))); Check("inlined type Math.Sign(p)", I78_type(), R78(Hide(typeof(S).TypeHandle.Value)));
Check("direct other Math.Sign(p)", D78_other(), R78(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other Math.Sign(p)", I78_other(), R78(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)((UInt128)(ulong)p >> 8)", D79_fieldA(), R79(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)((UInt128)(ulong)p >> 8)", I79_fieldA(), R79(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)((UInt128)(ulong)p >> 8)", D79_fieldC(), R79(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)((UInt128)(ulong)p >> 8)", I79_fieldC(), R79(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)((UInt128)(ulong)p >> 8)", D79_data(), R79(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)((UInt128)(ulong)p >> 8)", I79_data(), R79(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)((UInt128)(ulong)p >> 8)", D79_func(), R79(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)((UInt128)(ulong)p >> 8)", I79_func(), R79(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)((UInt128)(ulong)p >> 8)", D79_type(), R79(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)((UInt128)(ulong)p >> 8)", I79_type(), R79(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)((UInt128)(ulong)p >> 8)", D79_other(), R79(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)((UInt128)(ulong)p >> 8)", I79_other(), R79(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", D80_fieldA(), R80(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", I80_fieldA(), R80(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", D80_fieldC(), R80(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", I80_fieldC(), R80(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", D80_data(), R80(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", I80_data(), R80(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", D80_func(), R80(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", I80_func(), R80(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", D80_type(), R80(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", I80_type(), R80(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", D80_other(), R80(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p & 0xFFFF) * 1.5 > 100 ? 1 : 2", I80_other(), R80(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p > int.MaxValue ? 1 : 2", D81_fieldA(), R81(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p > int.MaxValue ? 1 : 2", I81_fieldA(), R81(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p > int.MaxValue ? 1 : 2", D81_fieldC(), R81(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p > int.MaxValue ? 1 : 2", I81_fieldC(), R81(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p > int.MaxValue ? 1 : 2", D81_data(), R81(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p > int.MaxValue ? 1 : 2", I81_data(), R81(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p > int.MaxValue ? 1 : 2", D81_func(), R81(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p > int.MaxValue ? 1 : 2", I81_func(), R81(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p > int.MaxValue ? 1 : 2", D81_type(), R81(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p > int.MaxValue ? 1 : 2", I81_type(), R81(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p > int.MaxValue ? 1 : 2", D81_other(), R81(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p > int.MaxValue ? 1 : 2", I81_other(), R81(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA checked((int)(p & 0x7FFFFFFF))", D82_fieldA(), R82(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA checked((int)(p & 0x7FFFFFFF))", I82_fieldA(), R82(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC checked((int)(p & 0x7FFFFFFF))", D82_fieldC(), R82(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC checked((int)(p & 0x7FFFFFFF))", I82_fieldC(), R82(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data checked((int)(p & 0x7FFFFFFF))", D82_data(), R82(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data checked((int)(p & 0x7FFFFFFF))", I82_data(), R82(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func checked((int)(p & 0x7FFFFFFF))", D82_func(), R82(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func checked((int)(p & 0x7FFFFFFF))", I82_func(), R82(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type checked((int)(p & 0x7FFFFFFF))", D82_type(), R82(Hide(typeof(S).TypeHandle.Value))); Check("inlined type checked((int)(p & 0x7FFFFFFF))", I82_type(), R82(Hide(typeof(S).TypeHandle.Value)));
Check("direct other checked((int)(p & 0x7FFFFFFF))", D82_other(), R82(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other checked((int)(p & 0x7FFFFFFF))", I82_other(), R82(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)unchecked((ushort)(p >> 16))", D83_fieldA(), R83(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)unchecked((ushort)(p >> 16))", I83_fieldA(), R83(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)unchecked((ushort)(p >> 16))", D83_fieldC(), R83(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)unchecked((ushort)(p >> 16))", I83_fieldC(), R83(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)unchecked((ushort)(p >> 16))", D83_data(), R83(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)unchecked((ushort)(p >> 16))", I83_data(), R83(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)unchecked((ushort)(p >> 16))", D83_func(), R83(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)unchecked((ushort)(p >> 16))", I83_func(), R83(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)unchecked((ushort)(p >> 16))", D83_type(), R83(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)unchecked((ushort)(p >> 16))", I83_type(), R83(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)unchecked((ushort)(p >> 16))", D83_other(), R83(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)unchecked((ushort)(p >> 16))", I83_other(), R83(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (long)Math.Sqrt((double)p)", D84_fieldA(), R84(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (long)Math.Sqrt((double)p)", I84_fieldA(), R84(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (long)Math.Sqrt((double)p)", D84_fieldC(), R84(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (long)Math.Sqrt((double)p)", I84_fieldC(), R84(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (long)Math.Sqrt((double)p)", D84_data(), R84(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (long)Math.Sqrt((double)p)", I84_data(), R84(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (long)Math.Sqrt((double)p)", D84_func(), R84(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (long)Math.Sqrt((double)p)", I84_func(), R84(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (long)Math.Sqrt((double)p)", D84_type(), R84(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (long)Math.Sqrt((double)p)", I84_type(), R84(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (long)Math.Sqrt((double)p)", D84_other(), R84(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (long)Math.Sqrt((double)p)", I84_other(), R84(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA -(int)p", D85_fieldA(), R85(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA -(int)p", I85_fieldA(), R85(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC -(int)p", D85_fieldC(), R85(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC -(int)p", I85_fieldC(), R85(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data -(int)p", D85_data(), R85(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data -(int)p", I85_data(), R85(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func -(int)p", D85_func(), R85(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func -(int)p", I85_func(), R85(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type -(int)p", D85_type(), R85(Hide(typeof(S).TypeHandle.Value))); Check("inlined type -(int)p", I85_type(), R85(Hide(typeof(S).TypeHandle.Value)));
Check("direct other -(int)p", D85_other(), R85(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other -(int)p", I85_other(), R85(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA ~(int)p", D86_fieldA(), R86(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA ~(int)p", I86_fieldA(), R86(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC ~(int)p", D86_fieldC(), R86(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC ~(int)p", I86_fieldC(), R86(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data ~(int)p", D86_data(), R86(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data ~(int)p", I86_data(), R86(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func ~(int)p", D86_func(), R86(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func ~(int)p", I86_func(), R86(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type ~(int)p", D86_type(), R86(Hide(typeof(S).TypeHandle.Value))); Check("inlined type ~(int)p", I86_type(), R86(Hide(typeof(S).TypeHandle.Value)));
Check("direct other ~(int)p", D86_other(), R86(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other ~(int)p", I86_other(), R86(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (int)p < 0 ? 1 : 2", D87_fieldA(), R87(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (int)p < 0 ? 1 : 2", I87_fieldA(), R87(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (int)p < 0 ? 1 : 2", D87_fieldC(), R87(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (int)p < 0 ? 1 : 2", I87_fieldC(), R87(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (int)p < 0 ? 1 : 2", D87_data(), R87(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (int)p < 0 ? 1 : 2", I87_data(), R87(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (int)p < 0 ? 1 : 2", D87_func(), R87(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (int)p < 0 ? 1 : 2", I87_func(), R87(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (int)p < 0 ? 1 : 2", D87_type(), R87(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (int)p < 0 ? 1 : 2", I87_type(), R87(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (int)p < 0 ? 1 : 2", D87_other(), R87(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (int)p < 0 ? 1 : 2", I87_other(), R87(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p | (nint)Unsafe.AsPointer(ref S.a))", D88_fieldA(), R88(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p | (nint)Unsafe.AsPointer(ref S.a))", I88_fieldA(), R88(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p | (nint)Unsafe.AsPointer(ref S.a))", D88_fieldC(), R88(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p | (nint)Unsafe.AsPointer(ref S.a))", I88_fieldC(), R88(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p | (nint)Unsafe.AsPointer(ref S.a))", D88_data(), R88(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p | (nint)Unsafe.AsPointer(ref S.a))", I88_data(), R88(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p | (nint)Unsafe.AsPointer(ref S.a))", D88_func(), R88(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p | (nint)Unsafe.AsPointer(ref S.a))", I88_func(), R88(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p | (nint)Unsafe.AsPointer(ref S.a))", D88_type(), R88(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p | (nint)Unsafe.AsPointer(ref S.a))", I88_type(), R88(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p | (nint)Unsafe.AsPointer(ref S.a))", D88_other(), R88(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p | (nint)Unsafe.AsPointer(ref S.a))", I88_other(), R88(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p ^ (nint)Unsafe.AsPointer(ref T.x))", D89_fieldA(), R89(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p ^ (nint)Unsafe.AsPointer(ref T.x))", I89_fieldA(), R89(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p ^ (nint)Unsafe.AsPointer(ref T.x))", D89_fieldC(), R89(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p ^ (nint)Unsafe.AsPointer(ref T.x))", I89_fieldC(), R89(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p ^ (nint)Unsafe.AsPointer(ref T.x))", D89_data(), R89(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p ^ (nint)Unsafe.AsPointer(ref T.x))", I89_data(), R89(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p ^ (nint)Unsafe.AsPointer(ref T.x))", D89_func(), R89(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p ^ (nint)Unsafe.AsPointer(ref T.x))", I89_func(), R89(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p ^ (nint)Unsafe.AsPointer(ref T.x))", D89_type(), R89(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p ^ (nint)Unsafe.AsPointer(ref T.x))", I89_type(), R89(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p ^ (nint)Unsafe.AsPointer(ref T.x))", D89_other(), R89(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p ^ (nint)Unsafe.AsPointer(ref T.x))", I89_other(), R89(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", D90_fieldA(), R90(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", I90_fieldA(), R90(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", D90_fieldC(), R90(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", I90_fieldC(), R90(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", D90_data(), R90(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", I90_data(), R90(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", D90_func(), R90(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", I90_func(), R90(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", D90_type(), R90(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", I90_type(), R90(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", D90_other(), R90(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (p + (nint)Unsafe.AsPointer(ref S.c)) >> 1", I90_other(), R90(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA 5 - p", D91_fieldA(), R91(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA 5 - p", I91_fieldA(), R91(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC 5 - p", D91_fieldC(), R91(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC 5 - p", I91_fieldC(), R91(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data 5 - p", D91_data(), R91(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data 5 - p", I91_data(), R91(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func 5 - p", D91_func(), R91(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func 5 - p", I91_func(), R91(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type 5 - p", D91_type(), R91(Hide(typeof(S).TypeHandle.Value))); Check("inlined type 5 - p", I91_type(), R91(Hide(typeof(S).TypeHandle.Value)));
Check("direct other 5 - p", D91_other(), R91(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other 5 - p", I91_other(), R91(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA (1L << 50) - p", D92_fieldA(), R92(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA (1L << 50) - p", I92_fieldA(), R92(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC (1L << 50) - p", D92_fieldC(), R92(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC (1L << 50) - p", I92_fieldC(), R92(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data (1L << 50) - p", D92_data(), R92(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data (1L << 50) - p", I92_data(), R92(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func (1L << 50) - p", D92_func(), R92(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func (1L << 50) - p", I92_func(), R92(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type (1L << 50) - p", D92_type(), R92(Hide(typeof(S).TypeHandle.Value))); Check("inlined type (1L << 50) - p", I92_type(), R92(Hide(typeof(S).TypeHandle.Value)));
Check("direct other (1L << 50) - p", D92_other(), R92(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other (1L << 50) - p", I92_other(), R92(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p % 1000 == 7 ? 1 : 2", D93_fieldA(), R93(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p % 1000 == 7 ? 1 : 2", I93_fieldA(), R93(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p % 1000 == 7 ? 1 : 2", D93_fieldC(), R93(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p % 1000 == 7 ? 1 : 2", I93_fieldC(), R93(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p % 1000 == 7 ? 1 : 2", D93_data(), R93(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p % 1000 == 7 ? 1 : 2", I93_data(), R93(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p % 1000 == 7 ? 1 : 2", D93_func(), R93(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p % 1000 == 7 ? 1 : 2", I93_func(), R93(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p % 1000 == 7 ? 1 : 2", D93_type(), R93(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p % 1000 == 7 ? 1 : 2", I93_type(), R93(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p % 1000 == 7 ? 1 : 2", D93_other(), R93(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p % 1000 == 7 ? 1 : 2", I93_other(), R93(Hide((nint)Unsafe.AsPointer(ref T.x))));
Check("direct fieldA p != 0 && (p & (p - 1)) == 0 ? 1 : 2", D94_fieldA(), R94(Hide((nint)Unsafe.AsPointer(ref S.a)))); Check("inlined fieldA p != 0 && (p & (p - 1)) == 0 ? 1 : 2", I94_fieldA(), R94(Hide((nint)Unsafe.AsPointer(ref S.a))));
Check("direct fieldC p != 0 && (p & (p - 1)) == 0 ? 1 : 2", D94_fieldC(), R94(Hide((nint)Unsafe.AsPointer(ref S.c)))); Check("inlined fieldC p != 0 && (p & (p - 1)) == 0 ? 1 : 2", I94_fieldC(), R94(Hide((nint)Unsafe.AsPointer(ref S.c))));
Check("direct data p != 0 && (p & (p - 1)) == 0 ? 1 : 2", D94_data(), R94(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data))))); Check("inlined data p != 0 && (p & (p - 1)) == 0 ? 1 : 2", I94_data(), R94(Hide((nint)Unsafe.AsPointer(ref MemoryMarshal.GetReference(S.Data)))));
Check("direct func p != 0 && (p & (p - 1)) == 0 ? 1 : 2", D94_func(), R94(Hide((nint)(delegate*<int, int>)&S.F))); Check("inlined func p != 0 && (p & (p - 1)) == 0 ? 1 : 2", I94_func(), R94(Hide((nint)(delegate*<int, int>)&S.F)));
Check("direct type p != 0 && (p & (p - 1)) == 0 ? 1 : 2", D94_type(), R94(Hide(typeof(S).TypeHandle.Value))); Check("inlined type p != 0 && (p & (p - 1)) == 0 ? 1 : 2", I94_type(), R94(Hide(typeof(S).TypeHandle.Value)));
Check("direct other p != 0 && (p & (p - 1)) == 0 ? 1 : 2", D94_other(), R94(Hide((nint)Unsafe.AsPointer(ref T.x)))); Check("inlined other p != 0 && (p & (p - 1)) == 0 ? 1 : 2", I94_other(), R94(Hide((nint)Unsafe.AsPointer(ref T.x))));
Console.WriteLine($"{count} checked, {bad} wrong"); return bad == 0 ? 100 : 1; } }
