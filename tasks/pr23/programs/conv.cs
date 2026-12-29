using System; using System.Runtime.CompilerServices;
static class P {
  const MethodImplOptions NI = MethodImplOptions.NoInlining;
  static ulong H; static int Bad;
  static readonly long[] L = { 0L, 1L, -1L, 2L, -2L, 127L, 128L, -128L, -129L, 129L, 254L, 255L, 256L, 257L, -255L, -256L, 32767L, 32768L, -32768L, -32769L, 65534L, 65535L, 65536L, 65537L, -65535L, -65536L, 2147483647L, 2147483648L, -2147483648L, -2147483649L, 4294967294L, 4294967295L, 4294967296L, 4294967297L, -4294967295L, -4294967296L, 16777217L, -16777217L, 33554435L, 9007199254740993L, -9007199254740993L, 9223372036854775807L, long.MinValue, 9223372036854774784L, 9223372036854775296L, 6148914691236517205L, -6148914691236517206L, 123456789012345678L };
  static readonly double[] D = { 0.0, -0.0, 0.4, -0.4, 0.5, -0.5, 0.99, -0.99, 1.0, -1.0, -1.01, 1.5, -1.5, 126.9, 127.0, 127.5, 127.99, 128.0, -128.0, -128.5, -128.99, -129.0, 254.9, 255.0, 255.5, 255.99, 256.0, 32767.0, 32767.5, 32768.0, -32768.0, -32768.5, -32769.0, 65535.0, 65535.5, 65536.0, 2147483520.0, 2147483647.0, 2147483647.5, 2147483648.0, -2147483648.0, -2147483648.5, -2147483649.0, -2147483904.0, 4294967040.0, 4294967295.0, 4294967295.5, 4294967296.0, 9223371487098961920.0, 9223372036854774784.0, 9223372036854775807.0, -9223372036854775808.0, -9223372036854777856.0, 18446742974197923840.0, 18446744073709549568.0, 18446744073709551615.0, 1e10, -1e10, 1e19, 1e20, -1e20, 1e38, 1e300, -1e300, 1e-40, double.NaN, double.PositiveInfinity, double.NegativeInfinity, double.Epsilon, double.MaxValue, double.MinValue, (double)float.MaxValue, (double)float.Epsilon };
  static void Add(long x) { H = (H ^ (ulong)x) * 1099511628211UL; H ^= H >> 29; }
  static void Add(float x) => Add(float.IsNaN(x) ? 77 : (long)BitConverter.SingleToInt32Bits(x)); static void Add(double x) => Add(double.IsNaN(x) ? 78 : BitConverter.DoubleToInt64Bits(x)); static void Add(ulong x) => Add((long)x);
  [MethodImpl(NI)] static sbyte U_sbyte_sbyte(sbyte x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_sbyte_sbyte(sbyte x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_sbyte_byte(sbyte x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_sbyte_byte(sbyte x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_sbyte_short(sbyte x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_sbyte_short(sbyte x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_sbyte_ushort(sbyte x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_sbyte_ushort(sbyte x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_sbyte_char(sbyte x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_sbyte_char(sbyte x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_sbyte_int(sbyte x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_sbyte_int(sbyte x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_sbyte_uint(sbyte x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_sbyte_uint(sbyte x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_sbyte_long(sbyte x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_sbyte_long(sbyte x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_sbyte_ulong(sbyte x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_sbyte_ulong(sbyte x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_sbyte_float(sbyte x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_sbyte_float(sbyte x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_sbyte_double(sbyte x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_sbyte_double(sbyte x) { return checked((double)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_byte_sbyte(sbyte x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_byte_sbyte(sbyte x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_byte_ushort(sbyte x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_byte_ushort(sbyte x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_sbyte_byte_int(sbyte x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_sbyte_byte_int(sbyte x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_sbyte_byte_uint(sbyte x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_sbyte_byte_uint(sbyte x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_sbyte_byte_long(sbyte x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_sbyte_byte_long(sbyte x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_sbyte_byte_float(sbyte x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_sbyte_byte_float(sbyte x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_short_sbyte(sbyte x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_short_sbyte(sbyte x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_short_ushort(sbyte x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_short_ushort(sbyte x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_sbyte_short_int(sbyte x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_sbyte_short_int(sbyte x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_sbyte_short_uint(sbyte x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_sbyte_short_uint(sbyte x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_sbyte_short_long(sbyte x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_sbyte_short_long(sbyte x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_sbyte_short_float(sbyte x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_sbyte_short_float(sbyte x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_ushort_sbyte(sbyte x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_ushort_sbyte(sbyte x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_sbyte_ushort_int(sbyte x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_sbyte_ushort_int(sbyte x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_sbyte_ushort_uint(sbyte x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_sbyte_ushort_uint(sbyte x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_sbyte_ushort_long(sbyte x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_sbyte_ushort_long(sbyte x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_sbyte_ushort_float(sbyte x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_sbyte_ushort_float(sbyte x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_char_sbyte(sbyte x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_char_sbyte(sbyte x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_char_ushort(sbyte x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_char_ushort(sbyte x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_sbyte_char_int(sbyte x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_sbyte_char_int(sbyte x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_sbyte_char_uint(sbyte x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_sbyte_char_uint(sbyte x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_sbyte_char_long(sbyte x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_sbyte_char_long(sbyte x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_sbyte_char_float(sbyte x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_sbyte_char_float(sbyte x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_int_sbyte(sbyte x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_int_sbyte(sbyte x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_int_ushort(sbyte x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_int_ushort(sbyte x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_sbyte_int_uint(sbyte x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_sbyte_int_uint(sbyte x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_sbyte_int_long(sbyte x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_sbyte_int_long(sbyte x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_sbyte_int_float(sbyte x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_sbyte_int_float(sbyte x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_uint_sbyte(sbyte x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_uint_sbyte(sbyte x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_uint_ushort(sbyte x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_uint_ushort(sbyte x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_sbyte_uint_int(sbyte x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_sbyte_uint_int(sbyte x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_sbyte_uint_long(sbyte x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_sbyte_uint_long(sbyte x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_sbyte_uint_float(sbyte x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_sbyte_uint_float(sbyte x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_long_sbyte(sbyte x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_long_sbyte(sbyte x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_long_ushort(sbyte x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_long_ushort(sbyte x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_sbyte_long_int(sbyte x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_sbyte_long_int(sbyte x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_sbyte_long_uint(sbyte x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_sbyte_long_uint(sbyte x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_sbyte_long_float(sbyte x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_sbyte_long_float(sbyte x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_ulong_sbyte(sbyte x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_ulong_sbyte(sbyte x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_ulong_ushort(sbyte x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_ulong_ushort(sbyte x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_sbyte_ulong_int(sbyte x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_sbyte_ulong_int(sbyte x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_sbyte_ulong_uint(sbyte x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_sbyte_ulong_uint(sbyte x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_sbyte_ulong_long(sbyte x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_sbyte_ulong_long(sbyte x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_sbyte_ulong_float(sbyte x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_sbyte_ulong_float(sbyte x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_float_sbyte(sbyte x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_float_sbyte(sbyte x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_float_ushort(sbyte x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_float_ushort(sbyte x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_sbyte_float_int(sbyte x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_sbyte_float_int(sbyte x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_sbyte_float_uint(sbyte x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_sbyte_float_uint(sbyte x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_sbyte_float_long(sbyte x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_sbyte_float_long(sbyte x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_sbyte_double_sbyte(sbyte x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_sbyte_double_sbyte(sbyte x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_sbyte_double_ushort(sbyte x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_sbyte_double_ushort(sbyte x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_sbyte_double_int(sbyte x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_sbyte_double_int(sbyte x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_sbyte_double_uint(sbyte x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_sbyte_double_uint(sbyte x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_sbyte_double_long(sbyte x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_sbyte_double_long(sbyte x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_sbyte_double_float(sbyte x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_sbyte_double_float(sbyte x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_byte_sbyte(byte x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_byte_sbyte(byte x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_byte_byte(byte x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_byte_byte(byte x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_byte_short(byte x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_byte_short(byte x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_byte_ushort(byte x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_byte_ushort(byte x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_byte_char(byte x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_byte_char(byte x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_byte_int(byte x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_byte_int(byte x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_byte_uint(byte x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_byte_uint(byte x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_byte_long(byte x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_byte_long(byte x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_byte_ulong(byte x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_byte_ulong(byte x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_byte_float(byte x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_byte_float(byte x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_byte_double(byte x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_byte_double(byte x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_byte_sbyte_ushort(byte x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_byte_sbyte_ushort(byte x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_byte_sbyte_int(byte x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_byte_sbyte_int(byte x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_byte_sbyte_uint(byte x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_byte_sbyte_uint(byte x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_byte_sbyte_long(byte x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_byte_sbyte_long(byte x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_byte_sbyte_float(byte x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_byte_sbyte_float(byte x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_byte_short_sbyte(byte x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_byte_short_sbyte(byte x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_byte_short_ushort(byte x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_byte_short_ushort(byte x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_byte_short_int(byte x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_byte_short_int(byte x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_byte_short_uint(byte x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_byte_short_uint(byte x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_byte_short_long(byte x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_byte_short_long(byte x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_byte_short_float(byte x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_byte_short_float(byte x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_byte_ushort_sbyte(byte x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_byte_ushort_sbyte(byte x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_byte_ushort_int(byte x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_byte_ushort_int(byte x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_byte_ushort_uint(byte x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_byte_ushort_uint(byte x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_byte_ushort_long(byte x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_byte_ushort_long(byte x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_byte_ushort_float(byte x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_byte_ushort_float(byte x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_byte_char_sbyte(byte x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_byte_char_sbyte(byte x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_byte_char_ushort(byte x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_byte_char_ushort(byte x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_byte_char_int(byte x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_byte_char_int(byte x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_byte_char_uint(byte x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_byte_char_uint(byte x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_byte_char_long(byte x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_byte_char_long(byte x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_byte_char_float(byte x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_byte_char_float(byte x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_byte_int_sbyte(byte x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_byte_int_sbyte(byte x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_byte_int_ushort(byte x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_byte_int_ushort(byte x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_byte_int_uint(byte x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_byte_int_uint(byte x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_byte_int_long(byte x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_byte_int_long(byte x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_byte_int_float(byte x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_byte_int_float(byte x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_byte_uint_sbyte(byte x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_byte_uint_sbyte(byte x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_byte_uint_ushort(byte x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_byte_uint_ushort(byte x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_byte_uint_int(byte x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_byte_uint_int(byte x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_byte_uint_long(byte x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_byte_uint_long(byte x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_byte_uint_float(byte x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_byte_uint_float(byte x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_byte_long_sbyte(byte x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_byte_long_sbyte(byte x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_byte_long_ushort(byte x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_byte_long_ushort(byte x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_byte_long_int(byte x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_byte_long_int(byte x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_byte_long_uint(byte x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_byte_long_uint(byte x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_byte_long_float(byte x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_byte_long_float(byte x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_byte_ulong_sbyte(byte x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_byte_ulong_sbyte(byte x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_byte_ulong_ushort(byte x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_byte_ulong_ushort(byte x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_byte_ulong_int(byte x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_byte_ulong_int(byte x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_byte_ulong_uint(byte x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_byte_ulong_uint(byte x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_byte_ulong_long(byte x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_byte_ulong_long(byte x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_byte_ulong_float(byte x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_byte_ulong_float(byte x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_byte_float_sbyte(byte x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_byte_float_sbyte(byte x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_byte_float_ushort(byte x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_byte_float_ushort(byte x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_byte_float_int(byte x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_byte_float_int(byte x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_byte_float_uint(byte x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_byte_float_uint(byte x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_byte_float_long(byte x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_byte_float_long(byte x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_byte_double_sbyte(byte x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_byte_double_sbyte(byte x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_byte_double_ushort(byte x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_byte_double_ushort(byte x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_byte_double_int(byte x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_byte_double_int(byte x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_byte_double_uint(byte x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_byte_double_uint(byte x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_byte_double_long(byte x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_byte_double_long(byte x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_byte_double_float(byte x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_byte_double_float(byte x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_short_sbyte(short x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_short_sbyte(short x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_short_byte(short x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_short_byte(short x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_short_short(short x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_short_short(short x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_short_ushort(short x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_short_ushort(short x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_short_char(short x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_short_char(short x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_short_int(short x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_short_int(short x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_short_uint(short x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_short_uint(short x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_short_long(short x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_short_long(short x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_short_ulong(short x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_short_ulong(short x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_short_float(short x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_short_float(short x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_short_double(short x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_short_double(short x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_short_sbyte_ushort(short x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_short_sbyte_ushort(short x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_short_sbyte_int(short x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_short_sbyte_int(short x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_short_sbyte_uint(short x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_short_sbyte_uint(short x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_short_sbyte_long(short x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_short_sbyte_long(short x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_short_sbyte_float(short x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_short_sbyte_float(short x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_short_byte_sbyte(short x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_short_byte_sbyte(short x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_short_byte_ushort(short x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_short_byte_ushort(short x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_short_byte_int(short x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_short_byte_int(short x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_short_byte_uint(short x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_short_byte_uint(short x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_short_byte_long(short x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_short_byte_long(short x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_short_byte_float(short x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_short_byte_float(short x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_short_ushort_sbyte(short x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_short_ushort_sbyte(short x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_short_ushort_int(short x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_short_ushort_int(short x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_short_ushort_uint(short x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_short_ushort_uint(short x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_short_ushort_long(short x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_short_ushort_long(short x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_short_ushort_float(short x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_short_ushort_float(short x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_short_char_sbyte(short x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_short_char_sbyte(short x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_short_char_ushort(short x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_short_char_ushort(short x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_short_char_int(short x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_short_char_int(short x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_short_char_uint(short x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_short_char_uint(short x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_short_char_long(short x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_short_char_long(short x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_short_char_float(short x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_short_char_float(short x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_short_int_sbyte(short x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_short_int_sbyte(short x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_short_int_ushort(short x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_short_int_ushort(short x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_short_int_uint(short x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_short_int_uint(short x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_short_int_long(short x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_short_int_long(short x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_short_int_float(short x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_short_int_float(short x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_short_uint_sbyte(short x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_short_uint_sbyte(short x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_short_uint_ushort(short x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_short_uint_ushort(short x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_short_uint_int(short x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_short_uint_int(short x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_short_uint_long(short x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_short_uint_long(short x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_short_uint_float(short x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_short_uint_float(short x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_short_long_sbyte(short x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_short_long_sbyte(short x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_short_long_ushort(short x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_short_long_ushort(short x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_short_long_int(short x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_short_long_int(short x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_short_long_uint(short x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_short_long_uint(short x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_short_long_float(short x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_short_long_float(short x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_short_ulong_sbyte(short x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_short_ulong_sbyte(short x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_short_ulong_ushort(short x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_short_ulong_ushort(short x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_short_ulong_int(short x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_short_ulong_int(short x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_short_ulong_uint(short x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_short_ulong_uint(short x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_short_ulong_long(short x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_short_ulong_long(short x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_short_ulong_float(short x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_short_ulong_float(short x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_short_float_sbyte(short x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_short_float_sbyte(short x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_short_float_ushort(short x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_short_float_ushort(short x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_short_float_int(short x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_short_float_int(short x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_short_float_uint(short x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_short_float_uint(short x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_short_float_long(short x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_short_float_long(short x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_short_double_sbyte(short x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_short_double_sbyte(short x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_short_double_ushort(short x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_short_double_ushort(short x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_short_double_int(short x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_short_double_int(short x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_short_double_uint(short x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_short_double_uint(short x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_short_double_long(short x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_short_double_long(short x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_short_double_float(short x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_short_double_float(short x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_ushort_sbyte(ushort x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_ushort_sbyte(ushort x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_ushort_byte(ushort x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_ushort_byte(ushort x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_ushort_short(ushort x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_ushort_short(ushort x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_ushort_ushort(ushort x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_ushort_ushort(ushort x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_ushort_char(ushort x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_ushort_char(ushort x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_ushort_int(ushort x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_ushort_int(ushort x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_ushort_uint(ushort x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_ushort_uint(ushort x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_ushort_long(ushort x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_ushort_long(ushort x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_ushort_ulong(ushort x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_ushort_ulong(ushort x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_ushort_float(ushort x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_ushort_float(ushort x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_ushort_double(ushort x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_ushort_double(ushort x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_ushort_sbyte_ushort(ushort x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_ushort_sbyte_ushort(ushort x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_ushort_sbyte_int(ushort x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_ushort_sbyte_int(ushort x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_ushort_sbyte_uint(ushort x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_ushort_sbyte_uint(ushort x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_ushort_sbyte_long(ushort x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_ushort_sbyte_long(ushort x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_ushort_sbyte_float(ushort x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_ushort_sbyte_float(ushort x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_byte_sbyte(ushort x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_byte_sbyte(ushort x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_ushort_byte_ushort(ushort x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_ushort_byte_ushort(ushort x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_ushort_byte_int(ushort x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_ushort_byte_int(ushort x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_ushort_byte_uint(ushort x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_ushort_byte_uint(ushort x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_ushort_byte_long(ushort x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_ushort_byte_long(ushort x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_ushort_byte_float(ushort x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_ushort_byte_float(ushort x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_short_sbyte(ushort x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_short_sbyte(ushort x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_ushort_short_ushort(ushort x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_ushort_short_ushort(ushort x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_ushort_short_int(ushort x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_ushort_short_int(ushort x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_ushort_short_uint(ushort x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_ushort_short_uint(ushort x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_ushort_short_long(ushort x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_ushort_short_long(ushort x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_ushort_short_float(ushort x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_ushort_short_float(ushort x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_char_sbyte(ushort x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_char_sbyte(ushort x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_ushort_char_ushort(ushort x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_ushort_char_ushort(ushort x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_ushort_char_int(ushort x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_ushort_char_int(ushort x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_ushort_char_uint(ushort x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_ushort_char_uint(ushort x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_ushort_char_long(ushort x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_ushort_char_long(ushort x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_ushort_char_float(ushort x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_ushort_char_float(ushort x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_int_sbyte(ushort x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_int_sbyte(ushort x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_ushort_int_ushort(ushort x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_ushort_int_ushort(ushort x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_ushort_int_uint(ushort x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_ushort_int_uint(ushort x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_ushort_int_long(ushort x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_ushort_int_long(ushort x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_ushort_int_float(ushort x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_ushort_int_float(ushort x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_uint_sbyte(ushort x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_uint_sbyte(ushort x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_ushort_uint_ushort(ushort x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_ushort_uint_ushort(ushort x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_ushort_uint_int(ushort x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_ushort_uint_int(ushort x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_ushort_uint_long(ushort x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_ushort_uint_long(ushort x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_ushort_uint_float(ushort x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_ushort_uint_float(ushort x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_long_sbyte(ushort x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_long_sbyte(ushort x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_ushort_long_ushort(ushort x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_ushort_long_ushort(ushort x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_ushort_long_int(ushort x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_ushort_long_int(ushort x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_ushort_long_uint(ushort x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_ushort_long_uint(ushort x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_ushort_long_float(ushort x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_ushort_long_float(ushort x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_ulong_sbyte(ushort x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_ulong_sbyte(ushort x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_ushort_ulong_ushort(ushort x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_ushort_ulong_ushort(ushort x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_ushort_ulong_int(ushort x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_ushort_ulong_int(ushort x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_ushort_ulong_uint(ushort x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_ushort_ulong_uint(ushort x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_ushort_ulong_long(ushort x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_ushort_ulong_long(ushort x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_ushort_ulong_float(ushort x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_ushort_ulong_float(ushort x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_float_sbyte(ushort x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_float_sbyte(ushort x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_ushort_float_ushort(ushort x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_ushort_float_ushort(ushort x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_ushort_float_int(ushort x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_ushort_float_int(ushort x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_ushort_float_uint(ushort x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_ushort_float_uint(ushort x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_ushort_float_long(ushort x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_ushort_float_long(ushort x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_ushort_double_sbyte(ushort x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_ushort_double_sbyte(ushort x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_ushort_double_ushort(ushort x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_ushort_double_ushort(ushort x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_ushort_double_int(ushort x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_ushort_double_int(ushort x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_ushort_double_uint(ushort x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_ushort_double_uint(ushort x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_ushort_double_long(ushort x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_ushort_double_long(ushort x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_ushort_double_float(ushort x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_ushort_double_float(ushort x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_char_sbyte(char x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_char_sbyte(char x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_char_byte(char x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_char_byte(char x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_char_short(char x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_char_short(char x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_char_ushort(char x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_char_ushort(char x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_char_char(char x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_char_char(char x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_char_int(char x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_char_int(char x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_char_uint(char x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_char_uint(char x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_char_long(char x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_char_long(char x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_char_ulong(char x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_char_ulong(char x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_char_float(char x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_char_float(char x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_char_double(char x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_char_double(char x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_char_sbyte_ushort(char x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_char_sbyte_ushort(char x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_char_sbyte_int(char x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_char_sbyte_int(char x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_char_sbyte_uint(char x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_char_sbyte_uint(char x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_char_sbyte_long(char x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_char_sbyte_long(char x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_char_sbyte_float(char x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_char_sbyte_float(char x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_char_byte_sbyte(char x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_char_byte_sbyte(char x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_char_byte_ushort(char x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_char_byte_ushort(char x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_char_byte_int(char x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_char_byte_int(char x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_char_byte_uint(char x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_char_byte_uint(char x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_char_byte_long(char x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_char_byte_long(char x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_char_byte_float(char x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_char_byte_float(char x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_char_short_sbyte(char x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_char_short_sbyte(char x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_char_short_ushort(char x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_char_short_ushort(char x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_char_short_int(char x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_char_short_int(char x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_char_short_uint(char x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_char_short_uint(char x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_char_short_long(char x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_char_short_long(char x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_char_short_float(char x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_char_short_float(char x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_char_ushort_sbyte(char x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_char_ushort_sbyte(char x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_char_ushort_int(char x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_char_ushort_int(char x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_char_ushort_uint(char x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_char_ushort_uint(char x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_char_ushort_long(char x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_char_ushort_long(char x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_char_ushort_float(char x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_char_ushort_float(char x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_char_int_sbyte(char x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_char_int_sbyte(char x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_char_int_ushort(char x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_char_int_ushort(char x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_char_int_uint(char x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_char_int_uint(char x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_char_int_long(char x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_char_int_long(char x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_char_int_float(char x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_char_int_float(char x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_char_uint_sbyte(char x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_char_uint_sbyte(char x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_char_uint_ushort(char x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_char_uint_ushort(char x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_char_uint_int(char x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_char_uint_int(char x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_char_uint_long(char x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_char_uint_long(char x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_char_uint_float(char x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_char_uint_float(char x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_char_long_sbyte(char x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_char_long_sbyte(char x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_char_long_ushort(char x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_char_long_ushort(char x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_char_long_int(char x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_char_long_int(char x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_char_long_uint(char x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_char_long_uint(char x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_char_long_float(char x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_char_long_float(char x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_char_ulong_sbyte(char x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_char_ulong_sbyte(char x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_char_ulong_ushort(char x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_char_ulong_ushort(char x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_char_ulong_int(char x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_char_ulong_int(char x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_char_ulong_uint(char x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_char_ulong_uint(char x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_char_ulong_long(char x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_char_ulong_long(char x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_char_ulong_float(char x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_char_ulong_float(char x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_char_float_sbyte(char x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_char_float_sbyte(char x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_char_float_ushort(char x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_char_float_ushort(char x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_char_float_int(char x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_char_float_int(char x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_char_float_uint(char x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_char_float_uint(char x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_char_float_long(char x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_char_float_long(char x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_char_double_sbyte(char x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_char_double_sbyte(char x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_char_double_ushort(char x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_char_double_ushort(char x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_char_double_int(char x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_char_double_int(char x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_char_double_uint(char x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_char_double_uint(char x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_char_double_long(char x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_char_double_long(char x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_char_double_float(char x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_char_double_float(char x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_int_sbyte(int x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_int_sbyte(int x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_int_byte(int x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_int_byte(int x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_int_short(int x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_int_short(int x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_int_ushort(int x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_int_ushort(int x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_int_char(int x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_int_char(int x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_int_int(int x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_int_int(int x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_int_uint(int x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_int_uint(int x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_int_long(int x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_int_long(int x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_int_ulong(int x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_int_ulong(int x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_int_float(int x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_int_float(int x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_int_double(int x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_int_double(int x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_int_sbyte_ushort(int x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_int_sbyte_ushort(int x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_int_sbyte_int(int x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_int_sbyte_int(int x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_int_sbyte_uint(int x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_int_sbyte_uint(int x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_int_sbyte_long(int x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_int_sbyte_long(int x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_int_sbyte_float(int x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_int_sbyte_float(int x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_int_byte_sbyte(int x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_int_byte_sbyte(int x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_int_byte_ushort(int x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_int_byte_ushort(int x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_int_byte_int(int x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_int_byte_int(int x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_int_byte_uint(int x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_int_byte_uint(int x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_int_byte_long(int x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_int_byte_long(int x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_int_byte_float(int x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_int_byte_float(int x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_int_short_sbyte(int x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_int_short_sbyte(int x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_int_short_ushort(int x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_int_short_ushort(int x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_int_short_int(int x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_int_short_int(int x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_int_short_uint(int x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_int_short_uint(int x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_int_short_long(int x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_int_short_long(int x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_int_short_float(int x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_int_short_float(int x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_int_ushort_sbyte(int x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_int_ushort_sbyte(int x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_int_ushort_int(int x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_int_ushort_int(int x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_int_ushort_uint(int x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_int_ushort_uint(int x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_int_ushort_long(int x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_int_ushort_long(int x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_int_ushort_float(int x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_int_ushort_float(int x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_int_char_sbyte(int x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_int_char_sbyte(int x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_int_char_ushort(int x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_int_char_ushort(int x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_int_char_int(int x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_int_char_int(int x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_int_char_uint(int x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_int_char_uint(int x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_int_char_long(int x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_int_char_long(int x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_int_char_float(int x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_int_char_float(int x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_int_uint_sbyte(int x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_int_uint_sbyte(int x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_int_uint_ushort(int x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_int_uint_ushort(int x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_int_uint_int(int x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_int_uint_int(int x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_int_uint_long(int x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_int_uint_long(int x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_int_uint_float(int x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_int_uint_float(int x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_int_long_sbyte(int x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_int_long_sbyte(int x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_int_long_ushort(int x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_int_long_ushort(int x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_int_long_int(int x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_int_long_int(int x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_int_long_uint(int x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_int_long_uint(int x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_int_long_float(int x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_int_long_float(int x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_int_ulong_sbyte(int x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_int_ulong_sbyte(int x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_int_ulong_ushort(int x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_int_ulong_ushort(int x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_int_ulong_int(int x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_int_ulong_int(int x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_int_ulong_uint(int x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_int_ulong_uint(int x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_int_ulong_long(int x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_int_ulong_long(int x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_int_ulong_float(int x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_int_ulong_float(int x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_int_float_sbyte(int x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_int_float_sbyte(int x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_int_float_ushort(int x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_int_float_ushort(int x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_int_float_int(int x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_int_float_int(int x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_int_float_uint(int x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_int_float_uint(int x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_int_float_long(int x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_int_float_long(int x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_int_double_sbyte(int x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_int_double_sbyte(int x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_int_double_ushort(int x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_int_double_ushort(int x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_int_double_int(int x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_int_double_int(int x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_int_double_uint(int x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_int_double_uint(int x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_int_double_long(int x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_int_double_long(int x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_int_double_float(int x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_int_double_float(int x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_uint_sbyte(uint x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_uint_sbyte(uint x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_uint_byte(uint x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_uint_byte(uint x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_uint_short(uint x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_uint_short(uint x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_uint_ushort(uint x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_uint_ushort(uint x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_uint_char(uint x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_uint_char(uint x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_uint_int(uint x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_uint_int(uint x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_uint_uint(uint x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_uint_uint(uint x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_uint_long(uint x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_uint_long(uint x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_uint_ulong(uint x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_uint_ulong(uint x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_uint_float(uint x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_uint_float(uint x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_uint_double(uint x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_uint_double(uint x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_uint_sbyte_ushort(uint x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_uint_sbyte_ushort(uint x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_uint_sbyte_int(uint x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_uint_sbyte_int(uint x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_uint_sbyte_uint(uint x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_uint_sbyte_uint(uint x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_uint_sbyte_long(uint x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_uint_sbyte_long(uint x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_uint_sbyte_float(uint x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_uint_sbyte_float(uint x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_uint_byte_sbyte(uint x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_uint_byte_sbyte(uint x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_uint_byte_ushort(uint x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_uint_byte_ushort(uint x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_uint_byte_int(uint x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_uint_byte_int(uint x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_uint_byte_uint(uint x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_uint_byte_uint(uint x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_uint_byte_long(uint x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_uint_byte_long(uint x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_uint_byte_float(uint x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_uint_byte_float(uint x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_uint_short_sbyte(uint x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_uint_short_sbyte(uint x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_uint_short_ushort(uint x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_uint_short_ushort(uint x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_uint_short_int(uint x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_uint_short_int(uint x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_uint_short_uint(uint x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_uint_short_uint(uint x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_uint_short_long(uint x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_uint_short_long(uint x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_uint_short_float(uint x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_uint_short_float(uint x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_uint_ushort_sbyte(uint x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_uint_ushort_sbyte(uint x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_uint_ushort_int(uint x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_uint_ushort_int(uint x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_uint_ushort_uint(uint x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_uint_ushort_uint(uint x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_uint_ushort_long(uint x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_uint_ushort_long(uint x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_uint_ushort_float(uint x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_uint_ushort_float(uint x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_uint_char_sbyte(uint x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_uint_char_sbyte(uint x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_uint_char_ushort(uint x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_uint_char_ushort(uint x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_uint_char_int(uint x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_uint_char_int(uint x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_uint_char_uint(uint x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_uint_char_uint(uint x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_uint_char_long(uint x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_uint_char_long(uint x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_uint_char_float(uint x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_uint_char_float(uint x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_uint_int_sbyte(uint x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_uint_int_sbyte(uint x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_uint_int_ushort(uint x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_uint_int_ushort(uint x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_uint_int_uint(uint x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_uint_int_uint(uint x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_uint_int_long(uint x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_uint_int_long(uint x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_uint_int_float(uint x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_uint_int_float(uint x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_uint_long_sbyte(uint x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_uint_long_sbyte(uint x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_uint_long_ushort(uint x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_uint_long_ushort(uint x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_uint_long_int(uint x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_uint_long_int(uint x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_uint_long_uint(uint x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_uint_long_uint(uint x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_uint_long_float(uint x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_uint_long_float(uint x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_uint_ulong_sbyte(uint x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_uint_ulong_sbyte(uint x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_uint_ulong_ushort(uint x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_uint_ulong_ushort(uint x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_uint_ulong_int(uint x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_uint_ulong_int(uint x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_uint_ulong_uint(uint x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_uint_ulong_uint(uint x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_uint_ulong_long(uint x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_uint_ulong_long(uint x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_uint_ulong_float(uint x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_uint_ulong_float(uint x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_uint_float_sbyte(uint x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_uint_float_sbyte(uint x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_uint_float_ushort(uint x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_uint_float_ushort(uint x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_uint_float_int(uint x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_uint_float_int(uint x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_uint_float_uint(uint x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_uint_float_uint(uint x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_uint_float_long(uint x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_uint_float_long(uint x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_uint_double_sbyte(uint x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_uint_double_sbyte(uint x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_uint_double_ushort(uint x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_uint_double_ushort(uint x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_uint_double_int(uint x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_uint_double_int(uint x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_uint_double_uint(uint x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_uint_double_uint(uint x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_uint_double_long(uint x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_uint_double_long(uint x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_uint_double_float(uint x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_uint_double_float(uint x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_long_sbyte(long x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_long_sbyte(long x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_long_byte(long x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_long_byte(long x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_long_short(long x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_long_short(long x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_long_ushort(long x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_long_ushort(long x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_long_char(long x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_long_char(long x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_long_int(long x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_long_int(long x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_long_uint(long x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_long_uint(long x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_long_long(long x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_long_long(long x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_long_ulong(long x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_long_ulong(long x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_long_float(long x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_long_float(long x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_long_double(long x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_long_double(long x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_long_sbyte_ushort(long x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_long_sbyte_ushort(long x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_long_sbyte_int(long x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_long_sbyte_int(long x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_long_sbyte_uint(long x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_long_sbyte_uint(long x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_long_sbyte_long(long x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_long_sbyte_long(long x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_long_sbyte_float(long x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_long_sbyte_float(long x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_long_byte_sbyte(long x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_long_byte_sbyte(long x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_long_byte_ushort(long x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_long_byte_ushort(long x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_long_byte_int(long x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_long_byte_int(long x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_long_byte_uint(long x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_long_byte_uint(long x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_long_byte_long(long x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_long_byte_long(long x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_long_byte_float(long x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_long_byte_float(long x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_long_short_sbyte(long x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_long_short_sbyte(long x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_long_short_ushort(long x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_long_short_ushort(long x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_long_short_int(long x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_long_short_int(long x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_long_short_uint(long x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_long_short_uint(long x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_long_short_long(long x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_long_short_long(long x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_long_short_float(long x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_long_short_float(long x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_long_ushort_sbyte(long x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_long_ushort_sbyte(long x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_long_ushort_int(long x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_long_ushort_int(long x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_long_ushort_uint(long x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_long_ushort_uint(long x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_long_ushort_long(long x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_long_ushort_long(long x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_long_ushort_float(long x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_long_ushort_float(long x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_long_char_sbyte(long x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_long_char_sbyte(long x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_long_char_ushort(long x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_long_char_ushort(long x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_long_char_int(long x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_long_char_int(long x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_long_char_uint(long x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_long_char_uint(long x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_long_char_long(long x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_long_char_long(long x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_long_char_float(long x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_long_char_float(long x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_long_int_sbyte(long x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_long_int_sbyte(long x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_long_int_ushort(long x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_long_int_ushort(long x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_long_int_uint(long x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_long_int_uint(long x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_long_int_long(long x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_long_int_long(long x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_long_int_float(long x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_long_int_float(long x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_long_uint_sbyte(long x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_long_uint_sbyte(long x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_long_uint_ushort(long x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_long_uint_ushort(long x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_long_uint_int(long x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_long_uint_int(long x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_long_uint_long(long x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_long_uint_long(long x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_long_uint_float(long x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_long_uint_float(long x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_long_ulong_sbyte(long x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_long_ulong_sbyte(long x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_long_ulong_ushort(long x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_long_ulong_ushort(long x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_long_ulong_int(long x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_long_ulong_int(long x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_long_ulong_uint(long x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_long_ulong_uint(long x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_long_ulong_long(long x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_long_ulong_long(long x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_long_ulong_float(long x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_long_ulong_float(long x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_long_float_sbyte(long x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_long_float_sbyte(long x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_long_float_ushort(long x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_long_float_ushort(long x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_long_float_int(long x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_long_float_int(long x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_long_float_uint(long x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_long_float_uint(long x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_long_float_long(long x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_long_float_long(long x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_long_double_sbyte(long x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_long_double_sbyte(long x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_long_double_ushort(long x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_long_double_ushort(long x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_long_double_int(long x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_long_double_int(long x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_long_double_uint(long x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_long_double_uint(long x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_long_double_long(long x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_long_double_long(long x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_long_double_float(long x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_long_double_float(long x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_ulong_sbyte(ulong x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_ulong_sbyte(ulong x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_ulong_byte(ulong x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_ulong_byte(ulong x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_ulong_short(ulong x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_ulong_short(ulong x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_ulong_ushort(ulong x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_ulong_ushort(ulong x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_ulong_char(ulong x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_ulong_char(ulong x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_ulong_int(ulong x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_ulong_int(ulong x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_ulong_uint(ulong x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_ulong_uint(ulong x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_ulong_long(ulong x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_ulong_long(ulong x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_ulong_ulong(ulong x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_ulong_ulong(ulong x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_ulong_float(ulong x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_ulong_float(ulong x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_ulong_double(ulong x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_ulong_double(ulong x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_ulong_sbyte_ushort(ulong x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_ulong_sbyte_ushort(ulong x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_ulong_sbyte_int(ulong x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_ulong_sbyte_int(ulong x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_ulong_sbyte_uint(ulong x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_ulong_sbyte_uint(ulong x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_ulong_sbyte_long(ulong x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_ulong_sbyte_long(ulong x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_ulong_sbyte_float(ulong x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_ulong_sbyte_float(ulong x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_byte_sbyte(ulong x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_byte_sbyte(ulong x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_ulong_byte_ushort(ulong x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_ulong_byte_ushort(ulong x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_ulong_byte_int(ulong x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_ulong_byte_int(ulong x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_ulong_byte_uint(ulong x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_ulong_byte_uint(ulong x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_ulong_byte_long(ulong x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_ulong_byte_long(ulong x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_ulong_byte_float(ulong x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_ulong_byte_float(ulong x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_short_sbyte(ulong x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_short_sbyte(ulong x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_ulong_short_ushort(ulong x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_ulong_short_ushort(ulong x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_ulong_short_int(ulong x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_ulong_short_int(ulong x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_ulong_short_uint(ulong x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_ulong_short_uint(ulong x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_ulong_short_long(ulong x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_ulong_short_long(ulong x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_ulong_short_float(ulong x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_ulong_short_float(ulong x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_ushort_sbyte(ulong x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_ushort_sbyte(ulong x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_ulong_ushort_int(ulong x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_ulong_ushort_int(ulong x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_ulong_ushort_uint(ulong x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_ulong_ushort_uint(ulong x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_ulong_ushort_long(ulong x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_ulong_ushort_long(ulong x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_ulong_ushort_float(ulong x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_ulong_ushort_float(ulong x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_char_sbyte(ulong x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_char_sbyte(ulong x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_ulong_char_ushort(ulong x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_ulong_char_ushort(ulong x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_ulong_char_int(ulong x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_ulong_char_int(ulong x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_ulong_char_uint(ulong x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_ulong_char_uint(ulong x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_ulong_char_long(ulong x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_ulong_char_long(ulong x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_ulong_char_float(ulong x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_ulong_char_float(ulong x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_int_sbyte(ulong x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_int_sbyte(ulong x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_ulong_int_ushort(ulong x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_ulong_int_ushort(ulong x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_ulong_int_uint(ulong x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_ulong_int_uint(ulong x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_ulong_int_long(ulong x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_ulong_int_long(ulong x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_ulong_int_float(ulong x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_ulong_int_float(ulong x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_uint_sbyte(ulong x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_uint_sbyte(ulong x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_ulong_uint_ushort(ulong x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_ulong_uint_ushort(ulong x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_ulong_uint_int(ulong x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_ulong_uint_int(ulong x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_ulong_uint_long(ulong x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_ulong_uint_long(ulong x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_ulong_uint_float(ulong x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_ulong_uint_float(ulong x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_long_sbyte(ulong x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_long_sbyte(ulong x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_ulong_long_ushort(ulong x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_ulong_long_ushort(ulong x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_ulong_long_int(ulong x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_ulong_long_int(ulong x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_ulong_long_uint(ulong x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_ulong_long_uint(ulong x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_ulong_long_float(ulong x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_ulong_long_float(ulong x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_float_sbyte(ulong x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_float_sbyte(ulong x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_ulong_float_ushort(ulong x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_ulong_float_ushort(ulong x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_ulong_float_int(ulong x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_ulong_float_int(ulong x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_ulong_float_uint(ulong x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_ulong_float_uint(ulong x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_ulong_float_long(ulong x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_ulong_float_long(ulong x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte U2_ulong_double_sbyte(ulong x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_ulong_double_sbyte(ulong x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_ulong_double_ushort(ulong x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_ulong_double_ushort(ulong x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_ulong_double_int(ulong x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_ulong_double_int(ulong x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_ulong_double_uint(ulong x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_ulong_double_uint(ulong x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_ulong_double_long(ulong x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_ulong_double_long(ulong x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_ulong_double_float(ulong x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_ulong_double_float(ulong x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_float_sbyte(float x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_float_sbyte(float x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_float_byte(float x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_float_byte(float x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_float_short(float x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_float_short(float x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_float_ushort(float x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_float_ushort(float x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_float_char(float x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_float_char(float x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_float_int(float x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_float_int(float x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_float_uint(float x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_float_uint(float x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_float_long(float x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_float_long(float x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_float_ulong(float x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_float_ulong(float x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_float_float(float x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_float_float(float x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_float_double(float x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_float_double(float x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_float_sbyte_ushort(float x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_float_sbyte_ushort(float x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_float_sbyte_int(float x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_float_sbyte_int(float x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_float_sbyte_uint(float x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_float_sbyte_uint(float x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_float_sbyte_long(float x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_float_sbyte_long(float x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_float_sbyte_float(float x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_float_sbyte_float(float x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_float_byte_sbyte(float x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_float_byte_sbyte(float x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_float_byte_ushort(float x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_float_byte_ushort(float x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_float_byte_int(float x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_float_byte_int(float x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_float_byte_uint(float x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_float_byte_uint(float x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_float_byte_long(float x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_float_byte_long(float x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_float_byte_float(float x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_float_byte_float(float x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_float_short_sbyte(float x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_float_short_sbyte(float x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_float_short_ushort(float x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_float_short_ushort(float x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_float_short_int(float x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_float_short_int(float x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_float_short_uint(float x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_float_short_uint(float x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_float_short_long(float x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_float_short_long(float x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_float_short_float(float x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_float_short_float(float x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_float_ushort_sbyte(float x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_float_ushort_sbyte(float x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_float_ushort_int(float x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_float_ushort_int(float x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_float_ushort_uint(float x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_float_ushort_uint(float x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_float_ushort_long(float x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_float_ushort_long(float x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_float_ushort_float(float x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_float_ushort_float(float x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_float_char_sbyte(float x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_float_char_sbyte(float x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_float_char_ushort(float x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_float_char_ushort(float x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_float_char_int(float x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_float_char_int(float x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_float_char_uint(float x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_float_char_uint(float x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_float_char_long(float x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_float_char_long(float x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_float_char_float(float x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_float_char_float(float x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_float_int_sbyte(float x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_float_int_sbyte(float x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_float_int_ushort(float x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_float_int_ushort(float x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_float_int_uint(float x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_float_int_uint(float x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_float_int_long(float x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_float_int_long(float x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_float_int_float(float x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_float_int_float(float x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_float_uint_sbyte(float x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_float_uint_sbyte(float x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_float_uint_ushort(float x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_float_uint_ushort(float x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_float_uint_int(float x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_float_uint_int(float x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_float_uint_long(float x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_float_uint_long(float x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_float_uint_float(float x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_float_uint_float(float x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_float_long_sbyte(float x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_float_long_sbyte(float x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_float_long_ushort(float x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_float_long_ushort(float x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_float_long_int(float x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_float_long_int(float x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_float_long_uint(float x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_float_long_uint(float x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_float_long_float(float x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_float_long_float(float x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_float_ulong_sbyte(float x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_float_ulong_sbyte(float x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_float_ulong_ushort(float x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_float_ulong_ushort(float x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_float_ulong_int(float x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_float_ulong_int(float x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_float_ulong_uint(float x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_float_ulong_uint(float x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_float_ulong_long(float x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_float_ulong_long(float x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_float_ulong_float(float x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_float_ulong_float(float x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_float_double_sbyte(float x) { return unchecked((sbyte)(double)x); }
  [MethodImpl(NI)] static sbyte C2_float_double_sbyte(float x) { return checked((sbyte)(double)x); }
  [MethodImpl(NI)] static ushort U2_float_double_ushort(float x) { return unchecked((ushort)(double)x); }
  [MethodImpl(NI)] static ushort C2_float_double_ushort(float x) { return checked((ushort)(double)x); }
  [MethodImpl(NI)] static int U2_float_double_int(float x) { return unchecked((int)(double)x); }
  [MethodImpl(NI)] static int C2_float_double_int(float x) { return checked((int)(double)x); }
  [MethodImpl(NI)] static uint U2_float_double_uint(float x) { return unchecked((uint)(double)x); }
  [MethodImpl(NI)] static uint C2_float_double_uint(float x) { return checked((uint)(double)x); }
  [MethodImpl(NI)] static long U2_float_double_long(float x) { return unchecked((long)(double)x); }
  [MethodImpl(NI)] static long C2_float_double_long(float x) { return checked((long)(double)x); }
  [MethodImpl(NI)] static float U2_float_double_float(float x) { return unchecked((float)(double)x); }
  [MethodImpl(NI)] static float C2_float_double_float(float x) { return checked((float)(double)x); }
  [MethodImpl(NI)] static sbyte U_double_sbyte(double x) { return unchecked((sbyte)x); }
  [MethodImpl(NI)] static sbyte C_double_sbyte(double x) { return checked((sbyte)x); }
  [MethodImpl(NI)] static byte U_double_byte(double x) { return unchecked((byte)x); }
  [MethodImpl(NI)] static byte C_double_byte(double x) { return checked((byte)x); }
  [MethodImpl(NI)] static short U_double_short(double x) { return unchecked((short)x); }
  [MethodImpl(NI)] static short C_double_short(double x) { return checked((short)x); }
  [MethodImpl(NI)] static ushort U_double_ushort(double x) { return unchecked((ushort)x); }
  [MethodImpl(NI)] static ushort C_double_ushort(double x) { return checked((ushort)x); }
  [MethodImpl(NI)] static char U_double_char(double x) { return unchecked((char)x); }
  [MethodImpl(NI)] static char C_double_char(double x) { return checked((char)x); }
  [MethodImpl(NI)] static int U_double_int(double x) { return unchecked((int)x); }
  [MethodImpl(NI)] static int C_double_int(double x) { return checked((int)x); }
  [MethodImpl(NI)] static uint U_double_uint(double x) { return unchecked((uint)x); }
  [MethodImpl(NI)] static uint C_double_uint(double x) { return checked((uint)x); }
  [MethodImpl(NI)] static long U_double_long(double x) { return unchecked((long)x); }
  [MethodImpl(NI)] static long C_double_long(double x) { return checked((long)x); }
  [MethodImpl(NI)] static ulong U_double_ulong(double x) { return unchecked((ulong)x); }
  [MethodImpl(NI)] static ulong C_double_ulong(double x) { return checked((ulong)x); }
  [MethodImpl(NI)] static float U_double_float(double x) { return unchecked((float)x); }
  [MethodImpl(NI)] static float C_double_float(double x) { return checked((float)x); }
  [MethodImpl(NI)] static double U_double_double(double x) { return unchecked((double)x); }
  [MethodImpl(NI)] static double C_double_double(double x) { return checked((double)x); }
  [MethodImpl(NI)] static ushort U2_double_sbyte_ushort(double x) { return unchecked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static ushort C2_double_sbyte_ushort(double x) { return checked((ushort)(sbyte)x); }
  [MethodImpl(NI)] static int U2_double_sbyte_int(double x) { return unchecked((int)(sbyte)x); }
  [MethodImpl(NI)] static int C2_double_sbyte_int(double x) { return checked((int)(sbyte)x); }
  [MethodImpl(NI)] static uint U2_double_sbyte_uint(double x) { return unchecked((uint)(sbyte)x); }
  [MethodImpl(NI)] static uint C2_double_sbyte_uint(double x) { return checked((uint)(sbyte)x); }
  [MethodImpl(NI)] static long U2_double_sbyte_long(double x) { return unchecked((long)(sbyte)x); }
  [MethodImpl(NI)] static long C2_double_sbyte_long(double x) { return checked((long)(sbyte)x); }
  [MethodImpl(NI)] static float U2_double_sbyte_float(double x) { return unchecked((float)(sbyte)x); }
  [MethodImpl(NI)] static float C2_double_sbyte_float(double x) { return checked((float)(sbyte)x); }
  [MethodImpl(NI)] static sbyte U2_double_byte_sbyte(double x) { return unchecked((sbyte)(byte)x); }
  [MethodImpl(NI)] static sbyte C2_double_byte_sbyte(double x) { return checked((sbyte)(byte)x); }
  [MethodImpl(NI)] static ushort U2_double_byte_ushort(double x) { return unchecked((ushort)(byte)x); }
  [MethodImpl(NI)] static ushort C2_double_byte_ushort(double x) { return checked((ushort)(byte)x); }
  [MethodImpl(NI)] static int U2_double_byte_int(double x) { return unchecked((int)(byte)x); }
  [MethodImpl(NI)] static int C2_double_byte_int(double x) { return checked((int)(byte)x); }
  [MethodImpl(NI)] static uint U2_double_byte_uint(double x) { return unchecked((uint)(byte)x); }
  [MethodImpl(NI)] static uint C2_double_byte_uint(double x) { return checked((uint)(byte)x); }
  [MethodImpl(NI)] static long U2_double_byte_long(double x) { return unchecked((long)(byte)x); }
  [MethodImpl(NI)] static long C2_double_byte_long(double x) { return checked((long)(byte)x); }
  [MethodImpl(NI)] static float U2_double_byte_float(double x) { return unchecked((float)(byte)x); }
  [MethodImpl(NI)] static float C2_double_byte_float(double x) { return checked((float)(byte)x); }
  [MethodImpl(NI)] static sbyte U2_double_short_sbyte(double x) { return unchecked((sbyte)(short)x); }
  [MethodImpl(NI)] static sbyte C2_double_short_sbyte(double x) { return checked((sbyte)(short)x); }
  [MethodImpl(NI)] static ushort U2_double_short_ushort(double x) { return unchecked((ushort)(short)x); }
  [MethodImpl(NI)] static ushort C2_double_short_ushort(double x) { return checked((ushort)(short)x); }
  [MethodImpl(NI)] static int U2_double_short_int(double x) { return unchecked((int)(short)x); }
  [MethodImpl(NI)] static int C2_double_short_int(double x) { return checked((int)(short)x); }
  [MethodImpl(NI)] static uint U2_double_short_uint(double x) { return unchecked((uint)(short)x); }
  [MethodImpl(NI)] static uint C2_double_short_uint(double x) { return checked((uint)(short)x); }
  [MethodImpl(NI)] static long U2_double_short_long(double x) { return unchecked((long)(short)x); }
  [MethodImpl(NI)] static long C2_double_short_long(double x) { return checked((long)(short)x); }
  [MethodImpl(NI)] static float U2_double_short_float(double x) { return unchecked((float)(short)x); }
  [MethodImpl(NI)] static float C2_double_short_float(double x) { return checked((float)(short)x); }
  [MethodImpl(NI)] static sbyte U2_double_ushort_sbyte(double x) { return unchecked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static sbyte C2_double_ushort_sbyte(double x) { return checked((sbyte)(ushort)x); }
  [MethodImpl(NI)] static int U2_double_ushort_int(double x) { return unchecked((int)(ushort)x); }
  [MethodImpl(NI)] static int C2_double_ushort_int(double x) { return checked((int)(ushort)x); }
  [MethodImpl(NI)] static uint U2_double_ushort_uint(double x) { return unchecked((uint)(ushort)x); }
  [MethodImpl(NI)] static uint C2_double_ushort_uint(double x) { return checked((uint)(ushort)x); }
  [MethodImpl(NI)] static long U2_double_ushort_long(double x) { return unchecked((long)(ushort)x); }
  [MethodImpl(NI)] static long C2_double_ushort_long(double x) { return checked((long)(ushort)x); }
  [MethodImpl(NI)] static float U2_double_ushort_float(double x) { return unchecked((float)(ushort)x); }
  [MethodImpl(NI)] static float C2_double_ushort_float(double x) { return checked((float)(ushort)x); }
  [MethodImpl(NI)] static sbyte U2_double_char_sbyte(double x) { return unchecked((sbyte)(char)x); }
  [MethodImpl(NI)] static sbyte C2_double_char_sbyte(double x) { return checked((sbyte)(char)x); }
  [MethodImpl(NI)] static ushort U2_double_char_ushort(double x) { return unchecked((ushort)(char)x); }
  [MethodImpl(NI)] static ushort C2_double_char_ushort(double x) { return checked((ushort)(char)x); }
  [MethodImpl(NI)] static int U2_double_char_int(double x) { return unchecked((int)(char)x); }
  [MethodImpl(NI)] static int C2_double_char_int(double x) { return checked((int)(char)x); }
  [MethodImpl(NI)] static uint U2_double_char_uint(double x) { return unchecked((uint)(char)x); }
  [MethodImpl(NI)] static uint C2_double_char_uint(double x) { return checked((uint)(char)x); }
  [MethodImpl(NI)] static long U2_double_char_long(double x) { return unchecked((long)(char)x); }
  [MethodImpl(NI)] static long C2_double_char_long(double x) { return checked((long)(char)x); }
  [MethodImpl(NI)] static float U2_double_char_float(double x) { return unchecked((float)(char)x); }
  [MethodImpl(NI)] static float C2_double_char_float(double x) { return checked((float)(char)x); }
  [MethodImpl(NI)] static sbyte U2_double_int_sbyte(double x) { return unchecked((sbyte)(int)x); }
  [MethodImpl(NI)] static sbyte C2_double_int_sbyte(double x) { return checked((sbyte)(int)x); }
  [MethodImpl(NI)] static ushort U2_double_int_ushort(double x) { return unchecked((ushort)(int)x); }
  [MethodImpl(NI)] static ushort C2_double_int_ushort(double x) { return checked((ushort)(int)x); }
  [MethodImpl(NI)] static uint U2_double_int_uint(double x) { return unchecked((uint)(int)x); }
  [MethodImpl(NI)] static uint C2_double_int_uint(double x) { return checked((uint)(int)x); }
  [MethodImpl(NI)] static long U2_double_int_long(double x) { return unchecked((long)(int)x); }
  [MethodImpl(NI)] static long C2_double_int_long(double x) { return checked((long)(int)x); }
  [MethodImpl(NI)] static float U2_double_int_float(double x) { return unchecked((float)(int)x); }
  [MethodImpl(NI)] static float C2_double_int_float(double x) { return checked((float)(int)x); }
  [MethodImpl(NI)] static sbyte U2_double_uint_sbyte(double x) { return unchecked((sbyte)(uint)x); }
  [MethodImpl(NI)] static sbyte C2_double_uint_sbyte(double x) { return checked((sbyte)(uint)x); }
  [MethodImpl(NI)] static ushort U2_double_uint_ushort(double x) { return unchecked((ushort)(uint)x); }
  [MethodImpl(NI)] static ushort C2_double_uint_ushort(double x) { return checked((ushort)(uint)x); }
  [MethodImpl(NI)] static int U2_double_uint_int(double x) { return unchecked((int)(uint)x); }
  [MethodImpl(NI)] static int C2_double_uint_int(double x) { return checked((int)(uint)x); }
  [MethodImpl(NI)] static long U2_double_uint_long(double x) { return unchecked((long)(uint)x); }
  [MethodImpl(NI)] static long C2_double_uint_long(double x) { return checked((long)(uint)x); }
  [MethodImpl(NI)] static float U2_double_uint_float(double x) { return unchecked((float)(uint)x); }
  [MethodImpl(NI)] static float C2_double_uint_float(double x) { return checked((float)(uint)x); }
  [MethodImpl(NI)] static sbyte U2_double_long_sbyte(double x) { return unchecked((sbyte)(long)x); }
  [MethodImpl(NI)] static sbyte C2_double_long_sbyte(double x) { return checked((sbyte)(long)x); }
  [MethodImpl(NI)] static ushort U2_double_long_ushort(double x) { return unchecked((ushort)(long)x); }
  [MethodImpl(NI)] static ushort C2_double_long_ushort(double x) { return checked((ushort)(long)x); }
  [MethodImpl(NI)] static int U2_double_long_int(double x) { return unchecked((int)(long)x); }
  [MethodImpl(NI)] static int C2_double_long_int(double x) { return checked((int)(long)x); }
  [MethodImpl(NI)] static uint U2_double_long_uint(double x) { return unchecked((uint)(long)x); }
  [MethodImpl(NI)] static uint C2_double_long_uint(double x) { return checked((uint)(long)x); }
  [MethodImpl(NI)] static float U2_double_long_float(double x) { return unchecked((float)(long)x); }
  [MethodImpl(NI)] static float C2_double_long_float(double x) { return checked((float)(long)x); }
  [MethodImpl(NI)] static sbyte U2_double_ulong_sbyte(double x) { return unchecked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static sbyte C2_double_ulong_sbyte(double x) { return checked((sbyte)(ulong)x); }
  [MethodImpl(NI)] static ushort U2_double_ulong_ushort(double x) { return unchecked((ushort)(ulong)x); }
  [MethodImpl(NI)] static ushort C2_double_ulong_ushort(double x) { return checked((ushort)(ulong)x); }
  [MethodImpl(NI)] static int U2_double_ulong_int(double x) { return unchecked((int)(ulong)x); }
  [MethodImpl(NI)] static int C2_double_ulong_int(double x) { return checked((int)(ulong)x); }
  [MethodImpl(NI)] static uint U2_double_ulong_uint(double x) { return unchecked((uint)(ulong)x); }
  [MethodImpl(NI)] static uint C2_double_ulong_uint(double x) { return checked((uint)(ulong)x); }
  [MethodImpl(NI)] static long U2_double_ulong_long(double x) { return unchecked((long)(ulong)x); }
  [MethodImpl(NI)] static long C2_double_ulong_long(double x) { return checked((long)(ulong)x); }
  [MethodImpl(NI)] static float U2_double_ulong_float(double x) { return unchecked((float)(ulong)x); }
  [MethodImpl(NI)] static float C2_double_ulong_float(double x) { return checked((float)(ulong)x); }
  [MethodImpl(NI)] static sbyte U2_double_float_sbyte(double x) { return unchecked((sbyte)(float)x); }
  [MethodImpl(NI)] static sbyte C2_double_float_sbyte(double x) { return checked((sbyte)(float)x); }
  [MethodImpl(NI)] static ushort U2_double_float_ushort(double x) { return unchecked((ushort)(float)x); }
  [MethodImpl(NI)] static ushort C2_double_float_ushort(double x) { return checked((ushort)(float)x); }
  [MethodImpl(NI)] static int U2_double_float_int(double x) { return unchecked((int)(float)x); }
  [MethodImpl(NI)] static int C2_double_float_int(double x) { return checked((int)(float)x); }
  [MethodImpl(NI)] static uint U2_double_float_uint(double x) { return unchecked((uint)(float)x); }
  [MethodImpl(NI)] static uint C2_double_float_uint(double x) { return checked((uint)(float)x); }
  [MethodImpl(NI)] static long U2_double_float_long(double x) { return unchecked((long)(float)x); }
  [MethodImpl(NI)] static long C2_double_float_long(double x) { return checked((long)(float)x); }
  [MethodImpl(NI)] static sbyte Loc_sbyte(sbyte x) { sbyte a = x; sbyte b = unchecked((sbyte)(a + 100)); sbyte c = unchecked((sbyte)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((sbyte)(a - 77)); if (a > b) c++; else b--; } return unchecked((sbyte)(a ^ b ^ c)); }
  [MethodImpl(NI)] static sbyte Upd_sbyte(sbyte x) { int h = 200; unchecked { x += (sbyte)h; x *= (sbyte)7; x >>= 1; x++; x = (sbyte)(0 - x); x = (sbyte)~x; } return x; }
  [MethodImpl(NI)] static sbyte UpdC_sbyte(sbyte x) { checked { x += (sbyte)2; x--; x *= (sbyte)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_sbyte(sbyte x) { bool b = x > 100; bool c = x == unchecked((sbyte)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_sbyte(sbyte x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_sbyte(sbyte x) { switch (x) { case (sbyte)0: return 5; case (sbyte)1: return 6; case (sbyte)2: return 9; case (sbyte)3: return 1; case (sbyte)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_sbyte_sbyte(sbyte x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_sbyte_byte(sbyte x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_sbyte_short(sbyte x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_sbyte_ushort(sbyte x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_sbyte_char(sbyte x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static byte Loc_byte(byte x) { byte a = x; byte b = unchecked((byte)(a + 100)); byte c = unchecked((byte)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((byte)(a - 77)); if (a > b) c++; else b--; } return unchecked((byte)(a ^ b ^ c)); }
  [MethodImpl(NI)] static byte Upd_byte(byte x) { int h = 200; unchecked { x += (byte)h; x *= (byte)7; x >>= 1; x++; x = (byte)(0 - x); x = (byte)~x; } return x; }
  [MethodImpl(NI)] static byte UpdC_byte(byte x) { checked { x += (byte)2; x--; x *= (byte)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_byte(byte x) { bool b = x > 100; bool c = x == unchecked((byte)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_byte(byte x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_byte(byte x) { switch (x) { case (byte)0: return 5; case (byte)1: return 6; case (byte)2: return 9; case (byte)3: return 1; case (byte)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_byte_sbyte(byte x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_byte_byte(byte x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_byte_short(byte x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_byte_ushort(byte x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_byte_char(byte x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static short Loc_short(short x) { short a = x; short b = unchecked((short)(a + 100)); short c = unchecked((short)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((short)(a - 77)); if (a > b) c++; else b--; } return unchecked((short)(a ^ b ^ c)); }
  [MethodImpl(NI)] static short Upd_short(short x) { int h = 200; unchecked { x += (short)h; x *= (short)7; x >>= 1; x++; x = (short)(0 - x); x = (short)~x; } return x; }
  [MethodImpl(NI)] static short UpdC_short(short x) { checked { x += (short)2; x--; x *= (short)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_short(short x) { bool b = x > 100; bool c = x == unchecked((short)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_short(short x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_short(short x) { switch (x) { case (short)0: return 5; case (short)1: return 6; case (short)2: return 9; case (short)3: return 1; case (short)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_short_sbyte(short x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_short_byte(short x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_short_short(short x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_short_ushort(short x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_short_char(short x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Loc_ushort(ushort x) { ushort a = x; ushort b = unchecked((ushort)(a + 100)); ushort c = unchecked((ushort)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((ushort)(a - 77)); if (a > b) c++; else b--; } return unchecked((ushort)(a ^ b ^ c)); }
  [MethodImpl(NI)] static ushort Upd_ushort(ushort x) { int h = 200; unchecked { x += (ushort)h; x *= (ushort)7; x >>= 1; x++; x = (ushort)(0 - x); x = (ushort)~x; } return x; }
  [MethodImpl(NI)] static ushort UpdC_ushort(ushort x) { checked { x += (ushort)2; x--; x *= (ushort)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_ushort(ushort x) { bool b = x > 100; bool c = x == unchecked((ushort)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_ushort(ushort x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_ushort(ushort x) { switch (x) { case (ushort)0: return 5; case (ushort)1: return 6; case (ushort)2: return 9; case (ushort)3: return 1; case (ushort)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_ushort_sbyte(ushort x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_ushort_byte(ushort x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_ushort_short(ushort x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_ushort_ushort(ushort x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_ushort_char(ushort x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static char Loc_char(char x) { char a = x; char b = unchecked((char)(a + 100)); char c = unchecked((char)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((char)(a - 77)); if (a > b) c++; else b--; } return unchecked((char)(a ^ b ^ c)); }
  [MethodImpl(NI)] static char Upd_char(char x) { int h = 200; unchecked { x += (char)h; x *= (char)7; x >>= 1; x++; x = (char)(0 - x); x = (char)~x; } return x; }
  [MethodImpl(NI)] static char UpdC_char(char x) { checked { x += (char)2; x--; x *= (char)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_char(char x) { bool b = x > 100; bool c = x == unchecked((char)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_char(char x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_char(char x) { switch (x) { case (char)0: return 5; case (char)1: return 6; case (char)2: return 9; case (char)3: return 1; case (char)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_char_sbyte(char x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_char_byte(char x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_char_short(char x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_char_ushort(char x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_char_char(char x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static int Loc_int(int x) { int a = x; int b = unchecked((int)(a + 100)); int c = unchecked((int)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((int)(a - 77)); if (a > b) c++; else b--; } return unchecked((int)(a ^ b ^ c)); }
  [MethodImpl(NI)] static int Upd_int(int x) { int h = 200; unchecked { x += (int)h; x *= (int)7; x >>= 1; x++; x = (int)(0 - x); x = (int)~x; } return x; }
  [MethodImpl(NI)] static int UpdC_int(int x) { checked { x += (int)2; x--; x *= (int)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_int(int x) { bool b = x > 100; bool c = x == unchecked((int)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_int(int x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_int(int x) { switch (x) { case (int)0: return 5; case (int)1: return 6; case (int)2: return 9; case (int)3: return 1; case (int)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_int_sbyte(int x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_int_byte(int x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_int_short(int x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_int_ushort(int x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_int_char(int x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static uint Loc_uint(uint x) { uint a = x; uint b = unchecked((uint)(a + 100)); uint c = unchecked((uint)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((uint)(a - 77)); if (a > b) c++; else b--; } return unchecked((uint)(a ^ b ^ c)); }
  [MethodImpl(NI)] static uint Upd_uint(uint x) { int h = 200; unchecked { x += (uint)h; x *= (uint)7; x >>= 1; x++; x = (uint)(0 - x); x = (uint)~x; } return x; }
  [MethodImpl(NI)] static uint UpdC_uint(uint x) { checked { x += (uint)2; x--; x *= (uint)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_uint(uint x) { bool b = x > 100; bool c = x == unchecked((uint)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_uint(uint x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_uint(uint x) { switch (x) { case (uint)0: return 5; case (uint)1: return 6; case (uint)2: return 9; case (uint)3: return 1; case (uint)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_uint_sbyte(uint x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_uint_byte(uint x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_uint_short(uint x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_uint_ushort(uint x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_uint_char(uint x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static long Loc_long(long x) { long a = x; long b = unchecked((long)(a + 100)); long c = unchecked((long)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((long)(a - 77)); if (a > b) c++; else b--; } return unchecked((long)(a ^ b ^ c)); }
  [MethodImpl(NI)] static long Upd_long(long x) { int h = 200; unchecked { x += (long)h; x *= (long)7; x >>= 1; x++; x = (long)(0 - x); x = (long)~x; } return x; }
  [MethodImpl(NI)] static long UpdC_long(long x) { checked { x += (long)2; x--; x *= (long)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_long(long x) { bool b = x > 100; bool c = x == unchecked((long)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_long(long x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_long(long x) { switch (x) { case (long)0: return 5; case (long)1: return 6; case (long)2: return 9; case (long)3: return 1; case (long)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_long_sbyte(long x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_long_byte(long x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_long_short(long x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_long_ushort(long x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_long_char(long x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static ulong Loc_ulong(ulong x) { ulong a = x; ulong b = unchecked((ulong)(a + 100)); ulong c = unchecked((ulong)(b * 3)); for (int i = 0; i < 5; i++) { a = unchecked((ulong)(a - 77)); if (a > b) c++; else b--; } return unchecked((ulong)(a ^ b ^ c)); }
  [MethodImpl(NI)] static ulong Upd_ulong(ulong x) { unchecked { x += 200; x *= 7; x >>= 1; x++; x = ~x; } return x; }
  [MethodImpl(NI)] static ulong UpdC_ulong(ulong x) { checked { x += (ulong)2; x--; x *= (ulong)2; } return x; }
  [MethodImpl(NI)] static bool Cmp_ulong(ulong x) { bool b = x > 100; bool c = x == unchecked((ulong)255); bool e = b ^ c; if (e) b = !c; return b | (x < 3); }
  [MethodImpl(NI)] static long Wide_ulong(ulong x) { long r = unchecked((long)x); uint u = unchecked((uint)x); return unchecked(r * 31 + u + (long)(ulong)x); }
  [MethodImpl(NI)] static int Sw_ulong(ulong x) { switch (x) { case (ulong)0: return 5; case (ulong)1: return 6; case (ulong)2: return 9; case (ulong)3: return 1; case (ulong)127: return 77; default: return -1; } }
  [MethodImpl(NI)] static sbyte Mix_ulong_sbyte(ulong x, sbyte y, bool z, long w, sbyte v) { sbyte r = z ? unchecked((sbyte)x) : y; if (r > v) r = unchecked((sbyte)(r + w)); return r; }
  [MethodImpl(NI)] static byte Mix_ulong_byte(ulong x, byte y, bool z, long w, byte v) { byte r = z ? unchecked((byte)x) : y; if (r > v) r = unchecked((byte)(r + w)); return r; }
  [MethodImpl(NI)] static short Mix_ulong_short(ulong x, short y, bool z, long w, short v) { short r = z ? unchecked((short)x) : y; if (r > v) r = unchecked((short)(r + w)); return r; }
  [MethodImpl(NI)] static ushort Mix_ulong_ushort(ulong x, ushort y, bool z, long w, ushort v) { ushort r = z ? unchecked((ushort)x) : y; if (r > v) r = unchecked((ushort)(r + w)); return r; }
  [MethodImpl(NI)] static char Mix_ulong_char(ulong x, char y, bool z, long w, char v) { char r = z ? unchecked((char)x) : y; if (r > v) r = unchecked((char)(r + w)); return r; }
  [MethodImpl(NI)] static bool Cmp_float(float x) { bool b = x > 100; bool c = x != x; return b | c; }
  [MethodImpl(NI)] static bool Cmp_double(double x) { bool b = x > 100; bool c = x != x; return b | c; }
  [MethodImpl(NI)] static bool Bool(bool a, bool b, int c) { bool d = a & !b; if (c > 3) d ^= b; return d == a; }
  [MethodImpl(NI)] static bool NotB(bool a) { return !a; }
  [MethodImpl(NI)] static char Sel(bool a, char b, char c) { return a ? b : c; }
  static void Main1() {
    R0();
    R60();
    R120();
    R180();
    R240();
    R300();
    R360();
    R420();
    R480();
    R540();
    R600();
    R660();
    R720();
    R780();
    R840();
    R900();
    R960();
    R1020();
    R1080();
    R1140();
    R1200();
    R1260();
    R1320();
    R1380();
    R1440();
    H = 0;
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_sbyte_sbyte(unchecked((sbyte)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_sbyte_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_sbyte_byte(unchecked((sbyte)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_sbyte_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_sbyte_short(unchecked((sbyte)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_sbyte_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_sbyte_ushort(unchecked((sbyte)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_sbyte_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_sbyte_char(unchecked((sbyte)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_sbyte_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_byte_sbyte(unchecked((byte)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_byte_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_byte_byte(unchecked((byte)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_byte_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_byte_short(unchecked((byte)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_byte_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_byte_ushort(unchecked((byte)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_byte_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_byte_char(unchecked((byte)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_byte_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_short_sbyte(unchecked((short)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_short_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_short_byte(unchecked((short)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_short_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_short_short(unchecked((short)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_short_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_short_ushort(unchecked((short)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_short_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_short_char(unchecked((short)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_short_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ushort_sbyte(unchecked((ushort)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_ushort_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ushort_byte(unchecked((ushort)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_ushort_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ushort_short(unchecked((ushort)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_ushort_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ushort_ushort(unchecked((ushort)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_ushort_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ushort_char(unchecked((ushort)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_ushort_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_char_sbyte(unchecked((char)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_char_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_char_byte(unchecked((char)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_char_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_char_short(unchecked((char)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_char_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_char_ushort(unchecked((char)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_char_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_char_char(unchecked((char)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_char_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_int_sbyte(unchecked((int)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_int_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_int_byte(unchecked((int)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_int_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_int_short(unchecked((int)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_int_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_int_ushort(unchecked((int)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_int_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_int_char(unchecked((int)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_int_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_uint_sbyte(unchecked((uint)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_uint_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_uint_byte(unchecked((uint)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_uint_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_uint_short(unchecked((uint)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_uint_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_uint_ushort(unchecked((uint)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_uint_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_uint_char(unchecked((uint)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_uint_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_long_sbyte(unchecked((long)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_long_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_long_byte(unchecked((long)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_long_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_long_short(unchecked((long)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_long_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_long_ushort(unchecked((long)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_long_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_long_char(unchecked((long)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_long_char " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ulong_sbyte(unchecked((ulong)L[i]), unchecked((sbyte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((sbyte)(L[i] >> 3)))); Console.WriteLine("Mix_ulong_sbyte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ulong_byte(unchecked((ulong)L[i]), unchecked((byte)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((byte)(L[i] >> 3)))); Console.WriteLine("Mix_ulong_byte " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ulong_short(unchecked((ulong)L[i]), unchecked((short)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((short)(L[i] >> 3)))); Console.WriteLine("Mix_ulong_short " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ulong_ushort(unchecked((ulong)L[i]), unchecked((ushort)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((ushort)(L[i] >> 3)))); Console.WriteLine("Mix_ulong_ushort " + H.ToString("x"));
    for (int i = 0; i < L.Length; i++) for (int j = 0; j < 3; j++) Add((long)Mix_ulong_char(unchecked((ulong)L[i]), unchecked((char)L[L.Length - 1 - i]), j == 1, L[(i * 7) % L.Length], unchecked((char)(L[i] >> 3)))); Console.WriteLine("Mix_ulong_char " + H.ToString("x"));
    for (int i = 0; i < 32; i++) Add(Bool((i & 1) != 0, (i & 2) != 0, i >> 2) ? 1L : 2L); Add(NotB(H == 5) ? 3L : 4L); Add(Sel(H != 0, (char)65535, (char)7)); Console.WriteLine("Bool " + H.ToString("x"));
  }
  static void R0() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_byte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_byte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_short(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_short(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_char(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_char(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_sbyte_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_sbyte_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_sbyte_ulong(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_sbyte_ulong(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_sbyte_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_sbyte_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_sbyte_double(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_sbyte_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_sbyte_double(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_sbyte_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_byte_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_byte_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_byte_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_byte_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_byte_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_byte_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_byte_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_byte_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_byte_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_byte_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_byte_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_byte_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_short_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_short_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_short_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_short_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_short_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_short_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_short_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_short_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_short_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_short_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_short_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_short_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ushort_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ushort_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ushort_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ushort_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ushort_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ushort_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ushort_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ushort_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_ushort_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_ushort_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_char_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_char_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_char_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_char_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_char_ushort " + H.ToString("x"));
  }
  static void R60() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_char_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_char_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_char_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_char_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_char_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_char_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_char_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_char_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_int_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_int_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_int_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_int_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_int_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_int_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_int_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_int_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_int_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_int_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_uint_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_uint_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_uint_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_uint_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_uint_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_uint_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_uint_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_uint_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_uint_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_uint_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_long_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_long_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_long_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_long_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_long_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_long_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_long_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_long_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_long_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_long_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ulong_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ulong_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ulong_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ulong_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ulong_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ulong_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ulong_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ulong_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_ulong_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_ulong_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_ulong_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_ulong_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_float_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_float_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_float_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_float_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_float_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_float_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_float_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_float_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_float_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_float_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_float_long " + H.ToString("x"));
  }
  static void R120() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_double_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_double_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_double_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_double_ushort(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_double_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_double_int(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_double_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_double_uint(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_sbyte_double_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_sbyte_double_long(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_sbyte_double_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_sbyte_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_sbyte_double_float(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_sbyte_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_short(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_short(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_char(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_char(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_byte_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_byte_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_byte_ulong(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_byte_ulong(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_byte_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_byte_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_byte_double(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_byte_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_byte_double(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_byte_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_sbyte_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_sbyte_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_sbyte_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_sbyte_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_sbyte_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_sbyte_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_sbyte_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_sbyte_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_sbyte_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_sbyte_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_short_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_short_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_short_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_short_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_short_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_short_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_short_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_short_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_short_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_short_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_short_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_short_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ushort_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ushort_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ushort_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ushort_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ushort_int " + H.ToString("x"));
  }
  static void R180() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ushort_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ushort_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ushort_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ushort_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_ushort_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_ushort_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_char_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_char_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_char_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_char_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_char_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_char_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_char_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_char_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_char_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_char_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_char_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_char_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_int_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_int_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_int_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_int_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_int_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_int_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_int_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_int_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_int_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_int_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_uint_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_uint_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_uint_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_uint_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_uint_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_uint_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_uint_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_uint_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_uint_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_uint_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_long_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_long_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_long_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_long_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_long_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_long_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_long_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_long_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_long_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_long_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ulong_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ulong_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ulong_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ulong_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ulong_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ulong_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ulong_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ulong_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_ulong_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_ulong_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_ulong_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_ulong_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_ulong_float " + H.ToString("x"));
  }
  static void R240() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_float_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_float_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_float_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_float_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_float_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_float_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_float_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_float_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_float_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_float_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_double_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_double_sbyte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_double_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_double_ushort(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_double_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_double_int(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_double_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_double_uint(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_byte_double_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_byte_double_long(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_byte_double_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_byte_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_byte_double_float(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_byte_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_byte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_byte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_char(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_char(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_short_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_short_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_short_ulong(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_short_ulong(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_short_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_short_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_short_double(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_short_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_short_double(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_short_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_sbyte_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_sbyte_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_sbyte_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_sbyte_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_sbyte_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_sbyte_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_sbyte_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_sbyte_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_sbyte_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_sbyte_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_byte_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_byte_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_byte_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_byte_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_byte_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_byte_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_byte_int " + H.ToString("x"));
  }
  static void R300() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_byte_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_byte_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_byte_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_byte_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_byte_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_byte_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ushort_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ushort_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ushort_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ushort_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ushort_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ushort_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ushort_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ushort_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_ushort_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_ushort_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_char_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_char_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_char_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_char_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_char_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_char_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_char_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_char_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_char_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_char_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_char_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_char_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_int_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_int_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_int_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_int_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_int_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_int_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_int_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_int_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_int_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_int_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_uint_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_uint_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_uint_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_uint_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_uint_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_uint_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_uint_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_uint_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_uint_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_uint_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_long_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_long_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_long_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_long_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_long_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_long_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_long_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_long_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_long_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_long_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ulong_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ulong_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ulong_sbyte " + H.ToString("x"));
  }
  static void R360() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ulong_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ulong_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ulong_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ulong_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ulong_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ulong_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_ulong_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_ulong_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_ulong_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_ulong_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_float_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_float_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_float_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_float_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_float_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_float_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_float_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_float_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_float_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_float_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_double_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_double_sbyte(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_double_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_double_ushort(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_double_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_double_int(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_double_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_double_uint(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_short_double_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_short_double_long(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_short_double_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_short_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_short_double_float(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_short_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_byte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_byte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_short(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_short(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_char(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_char(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ushort_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ushort_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_ushort_ulong(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_ushort_ulong(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_ushort_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_ushort_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_ushort_double(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ushort_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_ushort_double(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ushort_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_sbyte_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_sbyte_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_sbyte_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_sbyte_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_sbyte_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_sbyte_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_sbyte_uint " + H.ToString("x"));
  }
  static void R420() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_sbyte_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_sbyte_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_sbyte_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_sbyte_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_byte_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_byte_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_byte_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_byte_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_byte_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_byte_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_byte_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_byte_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_byte_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_byte_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_byte_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_byte_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_short_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_short_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_short_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_short_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_short_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_short_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_short_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_short_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_short_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_short_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_short_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_short_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_char_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_char_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_char_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_char_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_char_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_char_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_char_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_char_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_char_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_char_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_char_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_char_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_int_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_int_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_int_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_int_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_int_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_int_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_int_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_int_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_int_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_int_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_uint_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_uint_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_uint_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_uint_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_uint_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_uint_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_uint_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_uint_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_uint_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_uint_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_uint_float " + H.ToString("x"));
  }
  static void R480() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_long_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_long_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_long_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_long_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_long_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_long_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_long_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_long_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_long_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_long_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_ulong_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_ulong_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_ulong_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_ulong_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_ulong_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_ulong_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_ulong_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_ulong_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_ulong_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_ulong_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_ulong_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_ulong_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_float_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_float_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_float_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_float_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_float_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_float_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_float_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_float_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_float_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_float_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_double_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_double_sbyte(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_double_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_double_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_double_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_double_int(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_double_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_double_uint(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ushort_double_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ushort_double_long(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ushort_double_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ushort_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ushort_double_float(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ushort_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_byte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_byte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_short(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_short(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_char_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_char_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_long " + H.ToString("x"));
  }
  static void R540() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_char_ulong(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_char_ulong(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_char_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_char_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_char_double(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_char_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_char_double(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_char_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_sbyte_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_sbyte_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_sbyte_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_sbyte_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_sbyte_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_sbyte_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_sbyte_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_sbyte_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_sbyte_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_sbyte_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_byte_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_byte_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_byte_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_byte_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_byte_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_byte_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_byte_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_byte_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_byte_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_byte_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_byte_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_byte_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_short_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_short_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_short_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_short_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_short_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_short_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_short_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_short_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_short_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_short_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_short_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_short_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ushort_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ushort_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ushort_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ushort_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ushort_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ushort_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ushort_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ushort_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_ushort_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_ushort_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_int_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_int_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_int_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_int_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_int_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_int_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_int_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_int_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_int_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_int_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_int_float " + H.ToString("x"));
  }
  static void R600() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_uint_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_uint_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_uint_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_uint_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_uint_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_uint_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_uint_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_uint_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_uint_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_uint_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_long_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_long_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_long_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_long_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_long_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_long_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_long_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_long_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_long_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_long_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ulong_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ulong_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ulong_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ulong_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ulong_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ulong_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ulong_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ulong_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_ulong_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_ulong_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_ulong_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_ulong_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_float_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_float_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_float_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_float_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_float_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_float_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_float_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_float_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_float_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_float_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_double_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_double_sbyte(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_double_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_double_ushort(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_double_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_double_int(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_double_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_double_uint(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_char_double_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_char_double_long(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_char_double_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_char_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_char_double_float(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_char_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_byte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_byte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_short(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_short(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_short " + H.ToString("x"));
  }
  static void R660() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_char(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_char(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_int_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_int_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_int_ulong(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_int_ulong(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_int_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_int_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_int_double(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_int_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_int_double(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_int_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_sbyte_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_sbyte_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_sbyte_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_sbyte_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_sbyte_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_sbyte_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_sbyte_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_sbyte_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_sbyte_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_sbyte_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_byte_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_byte_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_byte_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_byte_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_byte_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_byte_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_byte_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_byte_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_byte_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_byte_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_byte_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_byte_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_short_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_short_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_short_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_short_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_short_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_short_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_short_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_short_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_short_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_short_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_short_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_short_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ushort_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ushort_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ushort_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ushort_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ushort_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ushort_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ushort_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ushort_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_ushort_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_ushort_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ushort_float " + H.ToString("x"));
  }
  static void R720() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_char_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_char_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_char_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_char_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_char_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_char_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_char_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_char_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_char_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_char_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_char_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_char_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_uint_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_uint_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_uint_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_uint_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_uint_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_uint_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_uint_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_uint_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_uint_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_uint_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_long_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_long_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_long_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_long_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_long_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_long_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_long_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_long_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_long_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_long_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ulong_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ulong_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ulong_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ulong_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ulong_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ulong_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ulong_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ulong_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_ulong_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_ulong_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_ulong_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_ulong_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_float_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_float_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_float_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_float_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_float_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_float_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_float_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_float_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_float_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_float_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_double_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_double_sbyte(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_double_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_double_ushort(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_double_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_double_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_double_int " + H.ToString("x"));
  }
  static void R780() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_double_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_double_uint(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_int_double_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_int_double_long(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_int_double_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_int_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_int_double_float(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_int_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_byte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_byte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_short(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_short(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_char(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_char(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_uint_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_uint_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_uint_ulong(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_uint_ulong(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_uint_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_uint_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_uint_double(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_uint_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_uint_double(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_uint_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_sbyte_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_sbyte_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_sbyte_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_sbyte_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_sbyte_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_sbyte_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_sbyte_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_sbyte_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_sbyte_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_sbyte_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_byte_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_byte_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_byte_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_byte_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_byte_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_byte_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_byte_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_byte_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_byte_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_byte_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_byte_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_byte_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_short_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_short_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_short_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_short_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_short_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_short_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_short_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_short_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_short_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_short_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_short_long " + H.ToString("x"));
  }
  static void R840() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_short_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_short_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ushort_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ushort_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ushort_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ushort_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ushort_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ushort_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ushort_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ushort_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_ushort_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_ushort_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_char_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_char_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_char_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_char_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_char_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_char_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_char_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_char_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_char_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_char_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_char_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_char_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_int_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_int_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_int_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_int_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_int_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_int_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_int_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_int_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_int_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_int_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_long_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_long_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_long_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_long_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_long_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_long_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_long_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_long_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_long_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_long_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ulong_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ulong_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ulong_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ulong_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ulong_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ulong_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ulong_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ulong_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_ulong_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_ulong_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_ulong_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_ulong_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_float_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_float_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_float_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_float_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_float_ushort " + H.ToString("x"));
  }
  static void R900() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_float_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_float_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_float_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_float_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_float_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_float_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_double_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_double_sbyte(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_double_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_double_ushort(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_double_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_double_int(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_double_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_double_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_uint_double_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_uint_double_long(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_uint_double_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_uint_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_uint_double_float(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_uint_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_byte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_byte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_short(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_short(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_char(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_char(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_long_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_long_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_long_ulong(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_long_ulong(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_long_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_long_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_long_double(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_long_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_long_double(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_long_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_sbyte_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_sbyte_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_sbyte_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_sbyte_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_sbyte_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_sbyte_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_sbyte_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_sbyte_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_sbyte_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_sbyte_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_byte_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_byte_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_byte_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_byte_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_byte_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_byte_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_byte_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_byte_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_byte_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_byte_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_byte_long " + H.ToString("x"));
  }
  static void R960() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_byte_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_byte_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_short_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_short_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_short_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_short_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_short_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_short_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_short_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_short_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_short_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_short_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_short_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_short_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ushort_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ushort_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ushort_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ushort_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ushort_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ushort_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ushort_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ushort_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_ushort_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_ushort_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_char_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_char_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_char_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_char_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_char_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_char_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_char_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_char_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_char_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_char_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_char_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_char_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_int_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_int_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_int_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_int_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_int_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_int_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_int_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_int_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_int_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_int_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_uint_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_uint_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_uint_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_uint_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_uint_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_uint_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_uint_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_uint_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_uint_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_uint_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ulong_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ulong_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ulong_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ulong_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ulong_ushort " + H.ToString("x"));
  }
  static void R1020() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ulong_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ulong_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ulong_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ulong_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_ulong_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_ulong_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_ulong_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_ulong_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_float_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_float_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_float_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_float_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_float_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_float_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_float_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_float_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_float_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_float_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_double_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_double_sbyte(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_double_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_double_ushort(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_double_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_double_int(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_double_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_double_uint(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_long_double_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_long_double_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_long_double_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_long_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_long_double_float(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_long_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_byte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_byte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_short(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_short(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_char(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_char(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U_ulong_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C_ulong_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_ulong_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_ulong_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_ulong_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_ulong_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U_ulong_double(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_ulong_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C_ulong_double(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_ulong_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_sbyte_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_sbyte_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_sbyte_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_sbyte_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_sbyte_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_sbyte_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_sbyte_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_sbyte_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_sbyte_long " + H.ToString("x"));
  }
  static void R1080() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_sbyte_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_sbyte_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_byte_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_byte_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_byte_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_byte_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_byte_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_byte_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_byte_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_byte_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_byte_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_byte_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_byte_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_byte_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_short_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_short_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_short_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_short_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_short_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_short_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_short_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_short_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_short_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_short_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_short_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_short_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_ushort_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_ushort_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_ushort_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_ushort_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_ushort_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_ushort_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_ushort_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_ushort_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_ushort_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_ushort_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_char_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_char_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_char_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_char_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_char_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_char_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_char_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_char_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_char_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_char_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_char_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_char_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_int_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_int_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_int_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_int_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_int_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_int_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_int_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_int_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_int_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_int_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_uint_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_uint_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_uint_sbyte " + H.ToString("x"));
  }
  static void R1140() {
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_uint_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_uint_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_uint_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_uint_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_uint_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_uint_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_uint_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_uint_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_long_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_long_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_long_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_long_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_long_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_long_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_long_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_long_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_long_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_long_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_float_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_float_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_float_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_float_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_float_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_float_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_float_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_float_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_float_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_float_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_double_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_double_sbyte(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_double_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_double_ushort(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_double_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_double_int(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_double_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_double_uint(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)U2_ulong_double_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)C2_ulong_double_long(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(U2_ulong_double_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_ulong_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(C2_ulong_double_float(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_ulong_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_byte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_byte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_short((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_short((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_char((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_char((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_float_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_float_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U_float_ulong((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C_float_ulong((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U_float_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C_float_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_float " + H.ToString("x"));
  }
  static void R1200() {
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U_float_double((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_float_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C_float_double((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_float_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_sbyte_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_sbyte_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_sbyte_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_sbyte_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_sbyte_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_sbyte_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_sbyte_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_sbyte_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_sbyte_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_sbyte_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_byte_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_byte_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_byte_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_byte_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_byte_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_byte_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_byte_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_byte_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_byte_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_byte_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_byte_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_byte_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_short_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_short_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_short_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_short_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_short_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_short_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_short_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_short_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_short_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_short_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_short_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_short_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ushort_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ushort_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ushort_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ushort_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ushort_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ushort_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ushort_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ushort_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_ushort_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_ushort_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_char_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_char_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_char_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_char_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_char_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_char_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_char_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_char_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_char_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_char_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_char_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_char_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_int_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_int_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_int_sbyte " + H.ToString("x"));
  }
  static void R1260() {
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_int_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_int_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_int_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_int_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_int_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_int_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_int_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_int_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_uint_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_uint_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_uint_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_uint_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_uint_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_uint_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_uint_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_uint_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_uint_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_uint_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_long_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_long_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_long_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_long_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_long_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_long_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_long_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_long_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_long_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_long_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ulong_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ulong_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ulong_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ulong_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ulong_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ulong_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ulong_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ulong_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_ulong_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_ulong_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_ulong_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_ulong_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_double_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_double_sbyte((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_double_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_double_ushort((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_double_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_double_int((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_double_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_double_uint((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_float_double_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_float_double_long((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_float_double_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_float_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_float_double_float((float)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_float_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_byte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_byte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_short((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_short((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_ushort " + H.ToString("x"));
  }
  static void R1320() {
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_char((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_char((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U_double_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C_double_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U_double_ulong((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C_double_ulong((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U_double_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C_double_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U_double_double((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U_double_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C_double_double((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C_double_double " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_sbyte_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_sbyte_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_sbyte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_sbyte_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_sbyte_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_sbyte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_sbyte_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_sbyte_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_sbyte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_sbyte_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_sbyte_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_sbyte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_sbyte_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_sbyte_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_sbyte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_byte_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_byte_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_byte_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_byte_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_byte_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_byte_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_byte_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_byte_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_byte_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_byte_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_byte_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_byte_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_byte_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_byte_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_byte_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_byte_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_byte_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_byte_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_short_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_short_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_short_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_short_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_short_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_short_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_short_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_short_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_short_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_short_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_short_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_short_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_short_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_short_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_short_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_short_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_short_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_short_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ushort_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ushort_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ushort_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ushort_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ushort_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ushort_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ushort_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ushort_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ushort_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ushort_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ushort_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ushort_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_ushort_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_ushort_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ushort_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_char_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_char_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_char_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_char_sbyte " + H.ToString("x"));
  }
  static void R1380() {
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_char_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_char_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_char_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_char_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_char_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_char_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_char_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_char_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_char_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_char_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_char_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_char_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_char_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_char_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_char_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_int_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_int_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_int_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_int_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_int_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_int_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_int_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_int_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_int_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_int_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_int_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_int_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_int_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_int_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_int_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_uint_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_uint_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_uint_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_uint_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_uint_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_uint_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_uint_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_uint_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_uint_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_uint_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_uint_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_uint_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_uint_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_uint_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_uint_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_long_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_long_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_long_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_long_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_long_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_long_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_long_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_long_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_long_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_long_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_long_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_long_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_long_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_long_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_long_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ulong_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ulong_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ulong_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ulong_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ulong_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ulong_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ulong_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ulong_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ulong_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ulong_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ulong_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ulong_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_ulong_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_ulong_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ulong_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(U2_double_ulong_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add(C2_double_ulong_float((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_ulong_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_float_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_float_sbyte((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_float_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_float_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_float_ushort((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_float_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_float_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_float_int((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_float_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_float_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_float_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_float_uint((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_float_uint " + H.ToString("x"));
  }
  static void R1440() {
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)U2_double_float_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("U2_double_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)C2_double_float_long((double)D[i])); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("C2_double_float_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_sbyte(unchecked((sbyte)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_sbyte(unchecked((sbyte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_sbyte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_byte(unchecked((byte)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_byte(unchecked((byte)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_byte " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_short(unchecked((short)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_short(unchecked((short)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_short " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_ushort(unchecked((ushort)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_ushort(unchecked((ushort)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_ushort " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_char(unchecked((char)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_char(unchecked((char)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_char " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_int(unchecked((int)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_int(unchecked((int)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_int " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_uint(unchecked((uint)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_uint(unchecked((uint)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_uint " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Loc_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Upd_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)UpdC_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_long(unchecked((long)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_long(unchecked((long)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_long " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(Loc_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Loc_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(Upd_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Upd_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add(UpdC_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("UpdC_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)(Cmp_ulong(unchecked((ulong)L[i])) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Wide_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Wide_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < L.Length; i++) { try { Add((long)Sw_ulong(unchecked((ulong)L[i]))); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Sw_ulong " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)(Cmp_float((float)D[i]) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_float " + H.ToString("x"));
    H = 14695981039346656037UL; for (int i = 0; i < D.Length; i++) { try { Add((long)(Cmp_double((double)D[i]) ? 1 : 0)); } catch (OverflowException) { Add(1234567L); } } Console.WriteLine("Cmp_double " + H.ToString("x"));
  }
  static int Main() { Main1(); return 100; }
}
