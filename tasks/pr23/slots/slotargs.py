#!/usr/bin/env python3
# slotargs.py SEED COUNT: calls of machine code with structs in one or two integer registers (and those that are not)
import random, sys
r = random.Random(int(sys.argv[1])); N = int(sys.argv[2])
S = [
 ('Empty', '', None), ('Empty2', 'public Empty A; public Empty B;', None),
 ('EmptyInt', 'public Empty E; public int A;', 'A'), ('IntEmpty', 'public long A; public Empty E;', 'A'),
 ('B1', 'public byte A;', 'A'), ('SB', 'public sbyte A;', 'A'), ('Sh', 'public short A;', 'A'), ('BB', 'public byte A; public byte B;', 'A B'),
 ('B3', 'public byte A; public byte B; public byte C;', 'A B C'), ('S3', 'public short A; public short B; public short C;', 'A B C'),
 ('I1', 'public int A;', 'A'), ('IB', 'public int A; public byte B;', 'A B'), ('I2', 'public int A; public int B;', 'A B'), ('I3', 'public int A; public int B; public int C;', 'A B C'),
 ('L1', 'public long A;', 'A'), ('LB', 'public long A; public byte B;', 'A B'), ('L2', 'public long A; public long B;', 'A B'), ('L3', 'public long A; public long B; public long C;', 'A B C'),
 ('F1', 'public float A;', 'A'), ('D1', 'public double A;', 'A'), ('FI', 'public float A; public int B;', 'A B'), ('LD', 'public long A; public double B;', 'A B'), ('DL', 'public double A; public long B;', 'A B'), ('F2', 'public float A; public float B;', 'A B'), ('LF', 'public long A; public float B;', 'A B'),
 ('Ref1', 'public string A;', 'A'), ('Ref2', 'public string A; public long B;', 'A B'), ('RefS', 'public string A; public byte B;', 'A B'),
 ('Nest', 'public I1 X; public B1 Y;', 'X.A Y.A'), ('Nest2', 'public L1 X; public I2 Y;', 'X.A Y.A Y.B'), ('NestF', 'public I1 X; public F1 Y;', 'X.A Y.A'),
 ('Pack1', 'public byte A; public int B;', 'A B', 'StructLayout(LayoutKind.Sequential, Pack = 1)'), ('Pack2', 'public byte A; public long B;', 'A B', 'StructLayout(LayoutKind.Sequential, Pack = 1)'),
 ('PackA', 'public int A; public byte B; public byte C;', 'A B C', 'StructLayout(LayoutKind.Sequential, Pack = 1)'),
 ('Ex1', '[FieldOffset(0)] public int A; [FieldOffset(4)] public int B;', 'A B', 'StructLayout(LayoutKind.Explicit)'),
 ('Ex2', '[FieldOffset(0)] public long A; [FieldOffset(0)] public int B;', 'A', 'StructLayout(LayoutKind.Explicit)'),
 ('Ex3', '[FieldOffset(0)] public double D; [FieldOffset(0)] public long A;', 'A', 'StructLayout(LayoutKind.Explicit)'),
 ('Ex4', '[FieldOffset(4)] public int A; [FieldOffset(8)] public int B;', 'A B', 'StructLayout(LayoutKind.Explicit, Size = 16)'),
 ('Sz', 'public int A;', 'A', 'StructLayout(LayoutKind.Sequential, Size = 12)'), ('Sz2', 'public byte A;', 'A', 'StructLayout(LayoutKind.Sequential, Size = 16)'),
 ('Arr', 'private int e;', None, 'InlineArray(3)'), ('Arr2', 'private byte e;', None, 'InlineArray(9)'), ('Arr3', 'private float e;', None, 'InlineArray(2)'),
 ('Wrap128', 'public Int128 A;', 'A'), ('Ptr', 'public nint A; public char B;', 'A B'),
 ('Gen<int>', None, 'A B'), ('Gen<string>', None, 'A B'), ('Gen<double>', None, 'A B'), ('Gen<I2>', None, 'A.A A.B B'), ('Gen<byte>', None, 'A B'),
]
P = ['byte', 'sbyte', 'short', 'ushort', 'char', 'bool', 'int', 'uint', 'long', 'ulong', 'string', 'nint', 'float', 'double', 'Int128', 'E1', 'E8', 'DateTime', 'Guid', 'decimal', 'Vector2', 'Vector64<int>', 'Vector128<byte>', 'int?', 'byte?', 'long?', 'DateTimeOffset', 'TimeSpan', '(int, string)', 'ReadOnlySpan<char>', 'Memory<int>', 'Half', 'CancellationToken']
RT = ['byte', 'sbyte', 'short', 'ushort', 'char', 'bool', 'int', 'uint', 'long', 'ulong', 'string', 'nint', 'E1', 'E8', 'void', 'I2', 'double', 'L2']
o = ['using System; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics; using System.Threading;',
 'enum E1 : sbyte { } enum E8 : ulong { } struct Gen<T> { public T A; public byte B; }']
fields = {}
for s in S:
    fields[s[0]] = s[2]
    if s[1] is None: continue
    o.append(('[%s] ' % s[3] if len(s) > 3 else '') + 'struct %s { %s }' % (s[0], s[1]))
names = [s[0] for s in S]
o.append('''unsafe static class V {
 static ulong x = 88172645463325252UL;
 public static ulong Next() { x ^= x << 13; x ^= x >> 7; x ^= x << 17; return x; }
 public static T Make<T>() { T v = default; if (RuntimeHelpers.IsReferenceOrContainsReferences<T>()) return MakeRef<T>(); int n = Unsafe.SizeOf<T>(); ref byte b = ref Unsafe.As<T, byte>(ref v); for (int i = 0; i < n; i++) Unsafe.Add(ref b, i) = (byte)Next(); if (v is bool) return (T)(object)((Next() & 1) != 0);
   return Clean(v); }
 static T MakeRef<T>() { string s = "s" + (Next() % 1000); object o; if (typeof(T) == typeof(string)) return (T)(object)s;
   if (typeof(T) == typeof(Ref1)) o = new Ref1 { A = s }; else if (typeof(T) == typeof(Ref2)) o = new Ref2 { A = s, B = (long)Next() }; else if (typeof(T) == typeof(RefS)) o = new RefS { A = s, B = (byte)Next() };
   else if (typeof(T) == typeof(Gen<string>)) o = new Gen<string> { A = s, B = (byte)Next() }; else if (typeof(T) == typeof((int, string))) o = ((int)Next(), s); else if (typeof(T) == typeof(Memory<int>)) o = new Memory<int>(new int[10], 2, (int)(Next() % 8)); else o = default(T);
   return (T)o; }
 // the padding is not passed
 static T Clean<T>(T v) => v is DateTime ? (T)(object)new DateTime((long)(Next() % 1000000000000)) : v is DateTimeOffset ? (T)(object)new DateTimeOffset((long)(Next() % 1000000000000), TimeSpan.Zero) : v is decimal ? (T)(object)(decimal)(long)Next() : typeof(T) == typeof(int?) ? (T)(object)(int)Next() : typeof(T) == typeof(byte?) ? (T)(object)(byte)Next() : typeof(T) == typeof(long?) ? (T)(object)(long)Next() : v;
 public static ulong H(ulong h, ulong v) => (h ^ v) * 1099511628211UL + 7;
 public static ulong Str(string s) { ulong h = 5; if (s != null) foreach (char c in s) h = H(h, c); return h; }''')
o.append('}')
def val(t, e):
    if t in ('float', 'Half'): return '(ulong)BitConverter.%s(%s)' % ('SingleToUInt32Bits' if t == 'float' else 'HalfToUInt16Bits', e)
    if t == 'double': return 'BitConverter.DoubleToUInt64Bits(%s)' % e
    if t == 'string': return 'V.Str(%s)' % e
    if t == 'bool': return '(%s ? 1UL : 0UL)' % e
    if t == 'Int128': return '(ulong)%s ^ (ulong)(%s >> 64)' % (e, e)
    if t in ('DateTime', 'TimeSpan', 'DateTimeOffset'): return '(ulong)%s.Ticks' % e
    if t in ('decimal', 'Guid', 'Vector2', 'Vector64<int>', 'Vector128<byte>', 'CancellationToken'): return '(ulong)(uint)%s.GetHashCode()' % e
    if t.endswith('?'): return '(%s.HasValue ? (ulong)%s.Value : 99UL)' % (e, e)
    if t == '(int, string)': return '(ulong)%s.Item1 ^ V.Str(%s.Item2)' % (e, e)
    if t == 'ReadOnlySpan<char>': return 'V.Str(%s.ToString())' % e
    if t == 'Memory<int>': return '(ulong)%s.Length' % e
    if t in fields:
        if t in ('Arr', 'Arr2', 'Arr3'): return '^'.join('((ulong)BitConverter.SingleToUInt32Bits(%s[%d]) << %d)' % (e, i, i) if t == 'Arr3' else '((ulong)%s[%d] << %d)' % (e, i, i * 3) for i in range({'Arr': 3, 'Arr2': 9, 'Arr3': 2}[t]))
        if fields[t] is None: return '3UL'
        return '^'.join('(V.U(%s.%s) << %d)' % (e, f, i) for i, f in enumerate(fields[t].split()))
    return '(ulong)%s' % e
i = o.index('}', 3)
o.insert(i, ' '.join('public static ulong U(%s v) => %s;' % (t, val(t, 'v')) for t in ['byte','sbyte','short','ushort','char','int','uint','long','ulong','nint','float','double','string','Int128']))
main = []
o.append('interface II { ' + ' '.join('' for _ in range(1)) + '}')
body = []; ibody = []
for k in range(N):
    n = r.randint(0, 6); ps = [r.choice(names) if r.random() < 0.55 else r.choice(P) for _ in range(n)]
    if r.random() < 0.5: # mostly small ones, so that the call can name its slots
        ps = [p if p not in ('L3', 'Guid', 'decimal') else 'int' for p in ps][:r.randint(1, 4)]
    kind = r.choice(['static', 'instance', 'virtual', 'interface', 'struct']); rt = r.choice(RT)
    sig = ', '.join('%s a%d' % (p, j) for j, p in enumerate(ps))
    code = 'ulong h = 1469598103934665603UL; ' + ('if (F != 17) h = 1; ' if kind != 'static' else '') + ' '.join('h = V.H(h, %s);' % val(p, 'a%d' % j) for j, p in enumerate(ps)) + ' Program.Got = h; '
    ret = {'void': '', 'string': 'return h.ToString();', 'bool': 'return (h & 1) != 0;', 'double': 'return (double)h;', 'I2': 'return new I2 { A = (int)h, B = (int)(h >> 32) };', 'L2': 'return new L2 { A = (long)h, B = 5 };'}.get(rt, 'return unchecked((%s)h);' % rt)
    exp = {'void': 'true', 'string': 'x == h.ToString()', 'bool': 'x == ((h & 1) != 0)', 'double': 'x == (double)h', 'I2': 'x.A == (int)h && x.B == (int)(h >> 32)', 'L2': 'x.A == (long)h && x.B == 5'}.get(rt, 'Program.Wide(%s) == unchecked((%s)(%s)h)' % (('(long)x', 'long', rt) if rt in ('byte', 'sbyte', 'short', 'ushort', 'char', 'int', 'uint', 'long', 'nint', 'E1') else ('(ulong)x', 'ulong', rt)))
    m = '[MethodImpl(MethodImplOptions.NoInlining)] public %s%s Target%d(%s) { %s%s }' % ({'static': 'static ', 'instance': '', 'virtual': 'virtual ', 'interface': '', 'struct': ''}[kind], rt, k, sig, code, ret)
    if kind == 'interface': o.append('interface IF%d { %s Target%d(%s); }' % (k, rt, k, sig))
    o.append('%s C%d%s { public int F = 17; public C%d() { } %s }' % ('struct' if kind == 'struct' else 'class', k, ' : IF%d' % k if kind == 'interface' else '', k, m))
    mk = ' '.join('%s v%d = %s;' % (p, j, '"abc".AsSpan(0, (int)(V.Next() & 3))' if p.startswith('ReadOnlySpan') else 'V.Make<%s>()' % p) for j, p in enumerate(ps))
    args = ', '.join(('v%d' % j) for j in range(len(ps)))
    recv = 'C%d' % k if kind == 'static' else 't'
    o.append('static class M%d { [MethodImpl(MethodImplOptions.NoInlining)] public static bool Make%d() { bool ok = true; %s for (int q = 0; q < 3; q++) { %s Program.Got = 0; ulong h = 1469598103934665603UL; %s %s%s.Target%d(%s); ok &= Program.Got == h; ok &= %s; } return ok; } }' % (k, k,
        '' if kind == 'static' else ('IF%d t = new C%d();' % (k, k) if kind == 'interface' else 'C%d t = new C%d();' % (k, k)), mk, ' '.join('h = V.H(h, %s);' % val(p, 'v%d' % j) for j, p in enumerate(ps)), '' if rt == 'void' else 'var x = ', recv, k, args, exp))
    main.append('if (!M%d.Make%d()) { bad++; if (bad < 20) Console.WriteLine("WRONG %d %s %s(%s)"); }' % (k, k, k, kind, rt, ', '.join(ps)))
o.append('static class Program { public static ulong Got; public static T Wide<T>(T v) => v; public static int Main() { int bad = 0; ')
for i in range(0, len(main), 100): o.append('bad += Part%d();' % (i // 100))
o.append('Console.WriteLine($"{%d - bad} right, {bad} wrong"); return bad == 0 ? 100 : 1; }' % N)
for i in range(0, len(main), 100): o.append('static int Part%d() { int bad = 0; %s return bad; }' % (i // 100, '\n'.join(main[i:i+100])))
o.append('}')
print('#nullable disable\n#pragma warning disable\n' + '\n'.join(o))
