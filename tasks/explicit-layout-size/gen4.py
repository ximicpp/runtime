# usage: gen3.py SEED COUNT > g.cs. Same types as gen2.py for the same seed. Precompile with crossgen2.
# Exit code 100: precompiled and equal to the runtime, 101: different, 102: equal, but a method was compiled at run time (proves nothing for it; expected without precompiling)
import random,sys
random.seed(int(sys.argv[1])); prim=[('byte',1),('short',2),('int',4),('long',8),('double',8),('System.Int128',16),('System.Runtime.Intrinsics.Vector128<int>',16)]
out=['using System; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Runtime; #nullable disable'.replace('; #','; \n#')]; structs=[]; calls=[]
def fields(n,own_ref):
    r=[];off=0
    for i in range(n):
        k=random.random()
        if k<.3 or (own_ref and i==0): t,s,a=('object',8,8)
        elif k<.5 and structs: t,s,ref=random.choice(structs); a=8 if ref else random.choice([1,2,4,8])
        else: t,s=random.choice(prim); a=random.choice([1,2,4,8]) if s<16 else random.choice([1,4,8,16])
        off=(off+a-1)//a*a; r.append((t,off,f'F{i}')); off+=s+random.choice([0,0,0,1,3])
    return r,off
def ex(kind,name,base=''):
    fs,sz=fields(random.randint(1,4),random.random()<.6); p=random.choice(['','',', Pack = 1',', Pack = 2',', Pack = 4',', Pack = 8',', Pack = 16']); z='' if random.random()<.8 else f', Size = {sz+random.randint(0,9)}'
    out.append(f'[StructLayout(LayoutKind.Explicit{p}{z})] public {kind} {name}{base} {{ '+' '.join(f'[FieldOffset({o})] public {t} {n};' for t,o,n in fs)+' }')
    ref=any(t=='object' or any(t==s[0] and s[2] for s in structs) for t,o,n in fs); return fs,sz+24,ref
def auto(kind,name,base=''):
    fs=[(random.choice([s[0] for s in structs]+['object']+[p[0] for p in prim[:5]]),0,f'G{i}') for i in range(random.randint(1,4))]
    seq='[StructLayout(LayoutKind.Sequential, Pack = %d)] '%random.choice([1,4,8]) if random.random()<.3 else ''
    out.append(f'{seq}public {kind} {name}{base} {{ '+' '.join(f'public {t} {n};' for t,o,n in fs)+' }'); return fs
def probe(name,fs): 
    off=' '.join(f'Raw.U[{k}] = Unsafe.ByteOffset(ref b, ref Unsafe.As<{t}, byte>(ref c.{n}));' for k,(t,o,n) in enumerate(fs))
    cmp=' '.join(f'Raw.Cmp("{name}.{n}", Raw.U[{k}], typeof({name}).GetField("{n}"));' for k,(t,o,n) in enumerate(fs))
    out.append(f'static class P_{name} {{ [MethodImpl(MethodImplOptions.NoInlining)] static void Off({name} c) {{ ref byte b = ref Unsafe.As<Raw>(c).B; {off} }} public static void Run() {{ var c = new {name}(); long j = JitInfo.GetCompiledMethodCount(true); Off(c); Raw.Count(JitInfo.GetCompiledMethodCount(true) - j, "{name}"); {cmp} }} }}'); calls.append(f'T("{name}", P_{name}.Run);')
out.append('public class Raw { public byte B; public static nint[] U = new nint[8]; public static int Bad, Jitted, Methods, NoLoad; public static void Count(long jitted, string n) { Methods++; if (jitted != 0) { Jitted++; Console.WriteLine(n + " compiled at run time"); } } static void Say(string n, long o, long r) { if (o != r) Bad++; Console.WriteLine($"{n} {o} {(o == r ? "same" : "DIFFERENT " + r)}"); } public static unsafe void Cmp(string n, nint o, FieldInfo f) => Say(n, o, *(int*)(f.FieldHandle.Value + IntPtr.Size + 4) & 0x7FFFFFF); public static void CmpSize(string n, int a, Type t) => Say(n, a, RuntimeHelpers.SizeOf(t.TypeHandle)); }')
N=int(sys.argv[2])
for i in range(N):
    fs,s,ref=ex('struct',f'S{i}'); structs.append((f'S{i}',s,ref)); calls.append(f'T("S{i}", () => {{ long j = JitInfo.GetCompiledMethodCount(true); int a = SizeS{i}.Get(); Raw.Count(JitInfo.GetCompiledMethodCount(true) - j, "S{i}"); Raw.CmpSize("S{i}", a, typeof(S{i})); }});'); out.append(f'static class SizeS{i} {{ [MethodImpl(MethodImplOptions.NoInlining)] public static int Get() => Unsafe.SizeOf<S{i}>(); }}')
for i in range(N):
    probe(f'A{i}',auto('class',f'A{i}'))
    fs,_,_=ex('class',f'E{i}'); probe(f'E{i}',fs); probe(f'D{i}',auto('class',f'D{i}',f' : E{i}')); probe(f'DD{i}',auto('class',f'DD{i}',f' : D{i}'))
out.append('static class M { static void T(string n, Action a) { try { a(); } catch (TypeLoadException) { Raw.NoLoad++; Console.WriteLine(n + " TypeLoadException"); } } static int Main() { Raw.U[0] = (nint)JitInfo.GetCompiledMethodCount(true); '+'\n'.join(calls)+' Console.WriteLine($"{Raw.Bad} different, {Raw.Jitted} of {Raw.Methods} methods compiled at run time, {Raw.NoLoad} types not loadable"); return Raw.Bad != 0 ? 101 : Raw.Jitted != 0 ? 102 : 100; } }')
print('\n'.join(out))
