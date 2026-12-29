# sigs.py > programs/signatures.cs: every kind of return type and argument type with small bodies. Each method either has to be refused by the backend
# or has to give the same value as the JIT; the driver compares with the value that was put in, so it needs no second run.
# Before each call the slots of the interpreter's stack are filled with numbers whose upper halves are not zero.
S=[]  # (C# type, value, how to compare: {0} = call, declaration)
def st(name,fields,attr=''):
    S.append((name,f'new {name} {{ '+', '.join(f'{n} = {v}' for _,n,v in fields)+' }' if fields else f'new {name}()',None,f'{attr}struct {name} {{ '+' '.join(f'public {t} {n};' for t,n,_ in fields)+' }'))
for t,v in [('bool','true'),('char',"'\\uFEDC'"),('sbyte','(sbyte)(-3)'),('byte','(byte)200'),('short','(short)(-300)'),('ushort','(ushort)65000'),('int','-5'),('uint','4000000000'),('E1','(E1)250'),('E2','(E2)(-2)'),('E4','(E4)(-7)')]:
    S.append((t,v,'({0} ? 1L : 0L)' if t=='bool' else '(long)({0})',None))
for t,v in [('long','-0x123456789AL'),('ulong','0xFEDCBA9876543210UL'),('E8','(E8)(-1L << 40)'),('nint','(nint)(-77)'),('nuint','(nuint)99')]: S.append((t,v,'unchecked((long)({0}))',None))
S+= [('float','1.5f','BitConverter.SingleToInt32Bits({0})',None),('double','-2.25','BitConverter.DoubleToInt64Bits({0})',None),('Half','(Half)1.5',None,None),('void*','(void*)0x1234','(long)({0})',None),('int*','(int*)0x5678','(long)({0})',None),('delegate*<int, int>','(delegate*<int, int>)0x9ABC','(long)({0})',None),
     ('object','P.Obj',None,None),('string','"abc"',None,None),('int[]','P.Arr',None,None),('Action','P.Act',None,None)]
I=lambda t,*v: [(t,'abcdefgh'[i],str(x)) for i,x in enumerate(v)]
st('B1',I('byte',201)); st('B2',I('byte',1,2)); st('B3',I('byte',1,2,3)); st('B4',I('byte',1,2,3,4)); st('B5',I('byte',1,2,3,4,5)); st('B7',I('byte',1,2,3,4,5,6,7)); st('B8',I('byte',1,2,3,4,5,6,7,8))
st('Sh1',I('short',-9)); st('Sh2',I('short',-1,2)); st('Sh3',I('short',-1,2,-3)); st('Sh4',I('short',-1,2,-3,4)); st('I1',I('int',-11)); st('I2',I('int',3,-4)); st('I3',I('int',3,-4,5)); st('I4',I('int',3,-4,5,-6)); st('I5',I('int',3,-4,5,-6,7))
st('L1',I('long',-1234567890123)); st('L2',I('long',5,-6)); st('L3',I('long',5,-6,7)); st('L4',I('long',5,-6,7,-8)); st('F1',I('float','1.5f')); st('F2',I('float','1.5f','-2.5f')); st('F3',I('float','1.5f','-2.5f','3.5f')); st('F4',I('float','1.5f','-2.5f','3.5f','4.5f')); st('D1',I('double',1.25)); st('D2',I('double',1.25,-2.5)); st('D4',I('double',1.25,-2.5,3.5,4.5))
st('N1',I('nint',-5)); st('O1',[('object','a','P.Obj')]); st('O2',[('object','a','P.Obj'),('string','b','"x"')]); st('OI',[('object','a','P.Obj'),('int','b','7')]); st('OL2',[('object','a','P.Obj'),('long','b','7'),('long','c','8')])
st('IF',[('int','a','7'),('float','b','2.5f')]); st('FI',[('float','a','2.5f'),('int','b','7')]); st('LI',[('long','a','9'),('int','b','-7')]); st('BI',[('byte','a','9'),('int','b','-7')]); st('BL',[('byte','a','9'),('long','b','-7')]); st('DI',[('double','a','9'),('int','b','-7')]); st('LD',[('long','a','9'),('double','b','-7')]); st('Ch1',[('char','a',"'z'")]); st('Bo1',[('bool','a','true')]); st('Bo2',[('bool','a','true'),('bool','b','true')])
st('Nest1',[('I1','a','new I1 { a = 4 }')]); st('Nest2',[('I1','a','new I1 { a = 4 }'),('F1','b','new F1 { a = 4 }')]); st('Nest3',[('I2','a','new I2 { a = 4, b = 5 }')]); st('NestE',[('Empty','a','new Empty()'),('int','b','6')]); st('Empty',[]); st('En1',[('E4','a','(E4)5')])
st('U4',[('int','a','0x40490fdb')],'[StructLayout(LayoutKind.Explicit)] '); st('U8',[('long','a','-1L')],'[StructLayout(LayoutKind.Explicit)] '); st('Sz8',[('byte','a','7')],'[StructLayout(LayoutKind.Sequential, Size = 8)] '); st('Sz5',[('int','a','7')],'[StructLayout(LayoutKind.Sequential, Size = 5)] '); st('Pk',[('byte','a','7'),('int','b','8'),('short','c','9')],'[StructLayout(LayoutKind.Sequential, Pack = 1)] ')
for i,(n,x) in enumerate([(s[0],s[3]) for s in S]):
    if n in('U4','U8'): t=S[i]; S[i]=(t[0],t[1],t[2],x.replace('public int a;','[FieldOffset(0)] public int a; [FieldOffset(0)] public float b; [FieldOffset(2)] public short c;').replace('public long a;','[FieldOffset(0)] public long a; [FieldOffset(0)] public double b; [FieldOffset(4)] public int c;'))
S+= [('int?','5',None,None),('byte?','(byte?)5',None,None),('long?','5L',None,None),('bool?','true',None,None),('(int, int)','(1, 2)',None,None),('(int, string)','(1, "q")',None,None),('Gen<int>','new Gen<int> { a = 5 }',None,'struct Gen<T> { public T a; }'),('Gen<string>','new Gen<string> { a = "g" }',None,None),('Gen<long>','new Gen<long> { a = 5 }',None,None),('Gen2<int>','new Gen2<int> { a = 5, b = 6 }',None,'struct Gen2<T> { public T a, b; }'),
     ('Vector64<int>','Vector64.Create(1, -2)',None,None),('Vector128<int>','Vector128.Create(1, -2, 3, -4)',None,None),('Vector256<int>','Vector256.Create(5)',None,None),('Vector2','new Vector2(1, 2)',None,None),('Vector3','new Vector3(1, 2, 3)',None,None),('Vector4','new Vector4(1, 2, 3, 4)',None,None),('Vector<int>','new Vector<int>(4)',None,None),('Int128','(Int128)(-5)',None,None),
     ('DateTime','new DateTime(2020, 1, 2)',None,None),('DateOnly','new DateOnly(2020, 1, 2)',None,None),('TimeSpan','new TimeSpan(99)',None,None),('Guid','new Guid(1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11)',None,None),('decimal','12.5m',None,None),('Index','new Index(3)',None,None),('Range','new Range(1, 2)',None,None),('IntPtr','(IntPtr)(-4)','(long)({0})',None),
     ('Span<int>','new Span<int>(P.Arr)','Len({0})',None),('ReadOnlySpan<char>','"span".AsSpan()','Len({0})',None),('Memory<int>','new Memory<int>(P.Arr)',None,None)]
N='[MethodImpl(MethodImplOptions.NoInlining)] '
pre=lambda k: ''.join(f'int p{i}, ' for i in range(k)); prea=lambda k: ''.join(f'{i + 1}, ' for i in range(k))
decl=[]; meth=[]; calls=[]
for n,(t,v,cmp,d) in enumerate(S):
    if d: decl.append(d)
    ptr='*' in t; ref='Span' in t; eq=lambda e,x: (f'{cmp.format(e)} == {cmp.format(x)}' if cmp else f'Eq<{t}>({e}, {x})')
    def T(name,call,want): calls.append(f'    Dirty(k); Check("{t.replace(chr(34),"")}", "{name}", {eq(call,want)});')
    def TI(name,call,want): calls.append(f'    Dirty(k); Check("{t}", "{name}", {call} == {want});')
    df=f'default({t})'
    for k in (0,7,9):
        a=', '.join(f'int p{i}' for i in range(k)); c=', '.join(str(i+1) for i in range(k))
        meth.append(f'  {N}static {t} D{n}_{k}({a}) => default;'); T(f'default, {k} arguments',f'D{n}_{k}({c})',df)
        meth.append(f'  {N}static {t} C{n}_{k}({a}) => {v};'); T(f'constant, {k} arguments',f'C{n}_{k}({c})',v)
        meth.append(f'  {N}static {t} X{n}_{k}({pre(k)}{t} x, int y) => x;'); T(f'argument {k}',f'X{n}_{k}({prea(k)}{v}, 8)',v)
        meth.append(f'  {N}static int J{n}_{k}({pre(k)}{t} x, int y) => y;'); TI(f'int behind argument {k}',f'J{n}_{k}({prea(k)}{v}, 8)','8')
        meth.append(f'  {N}static void V{n}_{k}({pre(k)}{t} x) {{ }}'); calls.append(f'    V{n}_{k}({prea(k)}{v});')
    meth.append(f'  {N}static {t} Q{n}(int a, int b) {{ {t} l = default; if (a > 5) l = {v}; return l; }}'); T('local, first way',f'Q{n}(k, 1)',f'(k > 5 ? {v} : {df})')
    meth.append(f'  {N}static {t} W{n}(int a, int b) => a < 100 ? {df} : {v};'); T('one of two, default',f'W{n}(k, 1)',df); T('one of two, constant',f'W{n}(k + 100, 1)',v)
    meth.append(f'  {N}static int M{n}(int a, int b) {{ {t} l; if (a > 5) l = {v}; return a + b; }}'); TI('unused local',f'M{n}(k, 1)','k + 1')
    meth.append(f'  {N}static {t} Y{n}({t} x, int y) {{ x = default; return x; }}'); T('argument overwritten',f'Y{n}({v}, 8)',df)
    meth.append(f'  {N}static int Z{n}(int y, ref {t} x) => y;'); calls.append(f'    {{ {t} l = {v}; Dirty(k); Check("{t}", "by reference", Z{n}(6, ref l) == 6); }}')
    meth.append(f'  {N}static int O{n}(int y, out {t} x) {{ x = default; return y; }}'); calls.append(f'    {{ {t} l = {v}; Dirty(k); Check("{t}", "out", O{n}(6, out l) == 6 && {eq("l",df)}); }}')
    meth.append(f'  {N}{t} H{n}(int a) => default;'); T('instance, default',f'Me.H{n}(1)',df)
    meth.append(f'  {N}int K{n}({t} x, int a) => a;'); TI('instance, int',f'Me.K{n}({v}, 9)','9')
    if not ptr and not ref:
        calls.append(f'    Dirty(k); Check("{t}", "generic method", Eq<{t}>(GD<{t}>(1, 2), default)); Dirty(k); Check("{t}", "generic argument", Eq<{t}>(GX<{t}>(1, {v}, 2), {v})); Dirty(k); Check("{t}", "int of a generic method", GI<{t}>({v}, 7) == 7);')
        calls.append(f'    Dirty(k); Check("{t}", "generic type", Eq<{t}>(GT<{t}>.D(1, 2), default)); Dirty(k); Check("{t}", "int of a generic type", GT<{t}>.I({v}, 7) == 7);')
        if d and 'Gen' not in t: decl[-1]=decl[-1].rstrip()[:-1]+f' {N}public {t} Same() => this; {N}public int Seven(int a) => a + 2; {N}public {t} Zero(int a) => default; }}'; T('struct instance, this',f'({v}).Same()',v); T('struct instance, default',f'({v}).Zero(1)',df); TI('struct instance, int',f'({v}).Seven(5)','7')
print('''// generated by sigs.py
using System; using System.Collections.Generic; using System.Numerics; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime.Intrinsics;
enum E1 : byte { } enum E2 : short { } enum E4 { } enum E8 : long { }''')
print('\n'.join(decl))
print(f'''static class GT<T> {{ {N}public static T D(int a, int b) => default; {N}public static int I(T x, int a) => a; }}
unsafe class P {{
  public static readonly object Obj = new object(); public static readonly int[] Arr = {{ 1, 2, 3 }}; public static readonly Action Act = () => {{ }}; static readonly P Me = new P(); static int Bad, Good; static long Sum;
  static int G1(int x) => x;
  // Long leaves numbers in the caller's area for arguments, Int takes them over to the upper halves of its int arguments on the interpreter's stack.
  {N}static void Long({', '.join(f'long p{i}' for i in range(14))}) {{ Sum += p12 * p13; }}
  {N}static int Int({', '.join(f'int p{i}' for i in range(14))}) {{ return {' + '.join(f'p{i}' for i in range(14))}; }}
  {N}static void Dirty(int k) {{ Long({', '.join(['-1']*14)}); Int({', '.join(str(-i) if i%2 else str(i) for i in range(13))}, k); }}
  static bool Eq<T>(T x, T y) => EqualityComparer<T>.Default.Equals(x, y);
  static long Len(Span<int> s) => s.Length + (s.Length > 0 ? s[0] * 100 : 0); static long Len(ReadOnlySpan<char> s) => s.Length + (s.Length > 0 ? s[0] * 100 : 0);
  static void Check(string type, string what, bool ok) {{ if (ok) Good++; else if (Bad++ < 60) Console.WriteLine("wrong: " + type + ", " + what); }}
  {N}static T GD<T>(int a, int b) => default; {N}static T GX<T>(int a, T x, int b) => x; {N}static int GI<T>(T x, int a) => a;''')
print('\n'.join(meth))
CH=60
parts=[calls[i:i+CH] for i in range(0,len(calls),CH)]
for i,p in enumerate(parts): print(f'  static void Part{i}(int k) {{\n'+'\n'.join(p)+'\n  }')
print('  static int Main() {\n    for (int k = 4; k < 8; k++) {\n'+'\n'.join(f'      Part{i}(k);' for i in range(len(parts)))+'\n    }\n    Console.WriteLine(Good + " right, " + Bad + " wrong"); return Bad == 0 ? 100 : 1;\n  }\n}')
