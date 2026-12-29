using System; using System.Runtime.CompilerServices; using System.Collections.Generic;
static class P { const MethodImplOptions N=MethodImplOptions.NoInlining; static SortedDictionary<string,int> R=new();
 static void H(string n,string s){ R.TryGetValue(n,out int h); foreach(char c in s) h=h*31+c; R[n]=h*31; }
 [MethodImpl(N)] static sbyte C_int_sbyte(int v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_int_byte(int v)=>checked((byte)v);
 [MethodImpl(N)] static short C_int_short(int v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_int_ushort(int v)=>checked((ushort)v);
 [MethodImpl(N)] static uint C_int_uint(int v)=>checked((uint)v);
 [MethodImpl(N)] static long C_int_long(int v)=>checked((long)v);
 [MethodImpl(N)] static ulong C_int_ulong(int v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_int_char(int v)=>checked((char)v);
 [MethodImpl(N)] static nint C_int_nint(int v)=>checked((nint)v);
 [MethodImpl(N)] static nuint C_int_nuint(int v)=>checked((nuint)v);
 [MethodImpl(N)] static sbyte C_uint_sbyte(uint v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_uint_byte(uint v)=>checked((byte)v);
 [MethodImpl(N)] static short C_uint_short(uint v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_uint_ushort(uint v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_uint_int(uint v)=>checked((int)v);
 [MethodImpl(N)] static long C_uint_long(uint v)=>checked((long)v);
 [MethodImpl(N)] static ulong C_uint_ulong(uint v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_uint_char(uint v)=>checked((char)v);
 [MethodImpl(N)] static nint C_uint_nint(uint v)=>checked((nint)v);
 [MethodImpl(N)] static nuint C_uint_nuint(uint v)=>checked((nuint)v);
 [MethodImpl(N)] static sbyte C_long_sbyte(long v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_long_byte(long v)=>checked((byte)v);
 [MethodImpl(N)] static short C_long_short(long v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_long_ushort(long v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_long_int(long v)=>checked((int)v);
 [MethodImpl(N)] static uint C_long_uint(long v)=>checked((uint)v);
 [MethodImpl(N)] static ulong C_long_ulong(long v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_long_char(long v)=>checked((char)v);
 [MethodImpl(N)] static nint C_long_nint(long v)=>checked((nint)v);
 [MethodImpl(N)] static nuint C_long_nuint(long v)=>checked((nuint)v);
 [MethodImpl(N)] static sbyte C_ulong_sbyte(ulong v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_ulong_byte(ulong v)=>checked((byte)v);
 [MethodImpl(N)] static short C_ulong_short(ulong v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_ulong_ushort(ulong v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_ulong_int(ulong v)=>checked((int)v);
 [MethodImpl(N)] static uint C_ulong_uint(ulong v)=>checked((uint)v);
 [MethodImpl(N)] static long C_ulong_long(ulong v)=>checked((long)v);
 [MethodImpl(N)] static char C_ulong_char(ulong v)=>checked((char)v);
 [MethodImpl(N)] static nint C_ulong_nint(ulong v)=>checked((nint)v);
 [MethodImpl(N)] static nuint C_ulong_nuint(ulong v)=>checked((nuint)v);
 [MethodImpl(N)] static sbyte C_nint_sbyte(nint v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_nint_byte(nint v)=>checked((byte)v);
 [MethodImpl(N)] static short C_nint_short(nint v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_nint_ushort(nint v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_nint_int(nint v)=>checked((int)v);
 [MethodImpl(N)] static uint C_nint_uint(nint v)=>checked((uint)v);
 [MethodImpl(N)] static long C_nint_long(nint v)=>checked((long)v);
 [MethodImpl(N)] static ulong C_nint_ulong(nint v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_nint_char(nint v)=>checked((char)v);
 [MethodImpl(N)] static nuint C_nint_nuint(nint v)=>checked((nuint)v);
 [MethodImpl(N)] static sbyte C_nuint_sbyte(nuint v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_nuint_byte(nuint v)=>checked((byte)v);
 [MethodImpl(N)] static short C_nuint_short(nuint v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_nuint_ushort(nuint v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_nuint_int(nuint v)=>checked((int)v);
 [MethodImpl(N)] static uint C_nuint_uint(nuint v)=>checked((uint)v);
 [MethodImpl(N)] static long C_nuint_long(nuint v)=>checked((long)v);
 [MethodImpl(N)] static ulong C_nuint_ulong(nuint v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_nuint_char(nuint v)=>checked((char)v);
 [MethodImpl(N)] static nint C_nuint_nint(nuint v)=>checked((nint)v);
 [MethodImpl(N)] static sbyte C_double_sbyte(double v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_double_byte(double v)=>checked((byte)v);
 [MethodImpl(N)] static short C_double_short(double v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_double_ushort(double v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_double_int(double v)=>checked((int)v);
 [MethodImpl(N)] static uint C_double_uint(double v)=>checked((uint)v);
 [MethodImpl(N)] static long C_double_long(double v)=>checked((long)v);
 [MethodImpl(N)] static ulong C_double_ulong(double v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_double_char(double v)=>checked((char)v);
 [MethodImpl(N)] static nint C_double_nint(double v)=>checked((nint)v);
 [MethodImpl(N)] static nuint C_double_nuint(double v)=>checked((nuint)v);
 [MethodImpl(N)] static sbyte C_float_sbyte(float v)=>checked((sbyte)v);
 [MethodImpl(N)] static byte C_float_byte(float v)=>checked((byte)v);
 [MethodImpl(N)] static short C_float_short(float v)=>checked((short)v);
 [MethodImpl(N)] static ushort C_float_ushort(float v)=>checked((ushort)v);
 [MethodImpl(N)] static int C_float_int(float v)=>checked((int)v);
 [MethodImpl(N)] static uint C_float_uint(float v)=>checked((uint)v);
 [MethodImpl(N)] static long C_float_long(float v)=>checked((long)v);
 [MethodImpl(N)] static ulong C_float_ulong(float v)=>checked((ulong)v);
 [MethodImpl(N)] static char C_float_char(float v)=>checked((char)v);
 [MethodImpl(N)] static nint C_float_nint(float v)=>checked((nint)v);
 [MethodImpl(N)] static nuint C_float_nuint(float v)=>checked((nuint)v);
 static int Main(){ long[] V={0,1,-1,127,128,-128,-129,255,256,32767,32768,-32768,-32769,65535,65536,int.MaxValue,int.MinValue,(long)int.MaxValue+1,(long)int.MinValue-1,uint.MaxValue,(long)uint.MaxValue+1,long.MaxValue,long.MinValue,unchecked((long)0x80000000FFFFFFFF),0x7FFFFFFF00000000};
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>sbyte",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>byte",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>short",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>ushort",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>uint",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>long",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>ulong",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>char",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>nint",s); }
  foreach(var o in V){ int v=unchecked((int)o); string s; try{ s=((long)unchecked((long)C_int_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("int>nuint",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>sbyte",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>byte",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>short",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>ushort",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>int",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>long",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>ulong",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>char",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>nint",s); }
  foreach(var o in V){ uint v=unchecked((uint)o); string s; try{ s=((long)unchecked((long)C_uint_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("uint>nuint",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>sbyte",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>byte",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>short",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>ushort",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>int",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>uint",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>ulong",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>char",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>nint",s); }
  foreach(var o in V){ long v=unchecked((long)o); string s; try{ s=((long)unchecked((long)C_long_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("long>nuint",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>sbyte",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>byte",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>short",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>ushort",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>int",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>uint",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>long",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>char",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>nint",s); }
  foreach(var o in V){ ulong v=unchecked((ulong)o); string s; try{ s=((long)unchecked((long)C_ulong_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("ulong>nuint",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>sbyte",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>byte",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>short",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>ushort",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>int",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>uint",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>long",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>ulong",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>char",s); }
  foreach(var o in V){ nint v=unchecked((nint)o); string s; try{ s=((long)unchecked((long)C_nint_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("nint>nuint",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>sbyte",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>byte",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>short",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>ushort",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>int",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>uint",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>long",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>ulong",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>char",s); }
  foreach(var o in V){ nuint v=unchecked((nuint)o); string s; try{ s=((long)unchecked((long)C_nuint_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("nuint>nint",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>sbyte",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>byte",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>short",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>ushort",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>int",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>uint",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>long",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>ulong",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>char",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>nint",s); }
  foreach(var o in V){ double v=unchecked((double)o); string s; try{ s=((long)unchecked((long)C_double_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("double>nuint",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_sbyte(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>sbyte",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_byte(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>byte",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_short(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>short",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_ushort(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>ushort",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_int(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>int",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_uint(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>uint",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_long(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>long",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_ulong(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>ulong",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_char(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>char",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_nint(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>nint",s); }
  foreach(var o in V){ float v=unchecked((float)o); string s; try{ s=((long)unchecked((long)C_float_nuint(v))).ToString(); } catch(OverflowException){ s="!"; } H("float>nuint",s); }
  foreach(var x in R) Console.Write(x.Key+"="+x.Value+"\n"); return 100; } }
