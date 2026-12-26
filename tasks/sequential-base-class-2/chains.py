"""gen.py SEED N OUT: random class chains with layout attributes; Set methods are precompiled, the check reads by reflection"""
import random,sys,os
NE=not os.environ.get('EXPL')   # EXPL=1: also explicit layout under another class with layout (wrong for another reason)
s,n,o=int(sys.argv[1]),int(sys.argv[2]),sys.argv[3]; r=random.Random(s)
VER=os.environ.get('VER')   # for --verify-type-and-field-layout: no explicit class without fields (that option reports a wrong base offset for its derived classes, also on 11.0.1 and main)
MORE=os.environ.get('MORE')   # also structs with auto layout as fields
P=['byte','sbyte','short','ushort','int','uint','long','ulong','float','double','nint']
NB=['bool','char']; SZ={'DateTime':8,'S5':16,'byte':1,'sbyte':1,'bool':1,'char':2,'short':2,'ushort':2,'int':4,'uint':4,'float':4,'long':8,'ulong':8,'double':8,'nint':8,'S1':16,'S2':3,'S3':6,'S4':24,'Guid':16,'decimal':16,'Int128':16,'object':8,'string':8,'E1':2}
ST=['S1','S2','S3','S4','Guid','decimal','Int128','E1']
if MORE: ST+=['DateTime','DateTime','S5','S5']
C=dict(DateTime='new DateTime(%d+%d)',S5='new S5 { a = (byte)%d, b = %d }',S1='new S1 { a = (byte)%d, b = %d }',S2='new S2 { a = (byte)%d, b = (byte)%d }',S3='new S3 { a = (short)%d, b = (byte)%d }',S4='new S4 { a = %d, c = (byte)%d }',E1='(E1)(%d+%d)',Guid='new Guid(%d,(short)%d,3,1,2,3,4,5,6,7,8)',decimal='(%d+%dm)',Int128='new Int128(%d,%d)',object='(object)(%d+%d)',string='("x"+%d+"_"+%d)',bool='(%d+%d!=-1)',char="(char)(%d+%d)")
TWO=os.environ.get('TWO'); out=open(o,'w'); lib=open(o.replace('.cs','.lib.cs'),'w') if TWO else out; print_=out.write
INL=set()
def plib(x): lib.write(x)
HEAD='''using System; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
#pragma warning disable
public struct S1 { public byte a; public long b; } public struct S2 { public byte a, b, c; } [StructLayout(LayoutKind.Sequential, Pack = 2)] public struct S3 { public short a; public int d0; public byte b { get => (byte)d0; set => d0 = value; } } public struct S4 { public long a; public int b; public byte c; public short d; } [StructLayout(LayoutKind.Auto)] public struct S5 { public byte a; public long b; public short c; } public enum E1 : ushort { A }
'''
if TWO: plib(HEAD); print_(HEAD[:HEAD.index('public struct S1')])
else: print_(HEAD)
L=[]
for i in range(n):
    depth=r.choice([1,1,1,2,2,3]); chain=[]; base='object'; prevlayout=None; f=0; sets=[]
    kinds=[]; k0=r.choice(['seq','seq','seq','exp','exp'])
    for d in range(1 if k0=='exp' and NE else depth):
        k=k0 if r.random()<.8 or NE else r.choice(['seq','exp']); kinds.append(k)
        fs=[r.choice(P if r.random()<.6 else (ST if r.random()<.6 else (NB if r.random()<.8 else ['object','string']))) for _ in range(r.choice([0,1,1,2,2,3,4]))]
        if k=='exp': fs=[x for x in fs if x not in('object','string')]
        if VER and k=='exp' and not fs: fs=['int']
        a='LayoutKind.'+('Sequential' if k=='seq' else 'Explicit')
        if r.random()<.35: a+=', Pack = %d'%r.choice([1,2,4,8,16,32])
        off=0; body=''
        for t in fs:
            if k=='exp':
                if r.random()<.7: off=(off+min(SZ[t],8)-1)//min(SZ[t],8)*min(SZ[t],8)
                body+='[FieldOffset(%d)] '%off; off+=SZ[t]
            body+='public %s f%d; '%(t,f); sets.append((f,t)); f+=1
        if r.random()<.25: a+=', Size = %d'%r.choice([1,3,8,off+r.randint(0,9)+4,20,33])
        nm='C%d_%d'%(i,d); g=''; q=''
        if r.random()<.2 and fs and k=='seq':   # generic class
            t0=fs[-1]; j=body.rindex('public '+t0+' '); body=body[:j]+'public T '+body[j+len('public '+t0+' '):]; g='<T>'; q='<'+t0+'>'
        w=plib if not TWO or r.random()<.7 and ('_' not in base or base in INL) else print_
        if w is plib: INL.add(nm+q)
        w('[StructLayout(%s)] public class %s%s : %s { %s}\n'%(a,nm,g,base,body)); base=nm+q
    for d in range(r.choice([1,1,2])):
        nm='A%d_%d'%(i,d); body=''
        for _ in range(r.randint(1,4)): t=r.choice(P+ST+NB+['object','string']); body+='public %s f%d; '%(t,f); sets.append((f,t)); f+=1
        print_('public class %s : %s { %s}\n'%(nm,base,body)); base=nm
    vals=[]
    for q,t in sets: vals.append((C.get(t) or '('+t+')(%d+%d)')%(r.randint(1,60),r.randint(1,60)))
    print_('static class T%d { [MethodImpl(MethodImplOptions.NoInlining)] public static void Set(%s o) { %s }\n [MethodImpl(MethodImplOptions.NoInlining)] public static object[] Exp() => new object[] { %s };\n [MethodImpl(MethodImplOptions.NoInlining)] public static void Run() { var o = new %s(); Set(o); X.Check(%d, o, Exp()); } }\n'%(i,base,' '.join('o.f%d = %s;'%(q,v) for (q,t),v in zip(sets,vals)),', '.join(vals),base,i)); L.append(i)
print_('''static class X { static int bad; // FieldInfo.GetValue crashes on Arm64 for fields that cross 16 bytes (dotnet/runtime 133236), so a method compiled at run time reads the field
static object Get(FieldInfo f, object o) { if (!RuntimeFeature.IsDynamicCodeSupported) return f.GetValue(o); var m = new DynamicMethod("", typeof(object), new[] { typeof(object) }, typeof(X).Module, true); var g = m.GetILGenerator(); g.Emit(OpCodes.Ldarg_0); g.Emit(OpCodes.Castclass, f.DeclaringType); g.Emit(OpCodes.Ldfld, f); if (f.FieldType.IsValueType) g.Emit(OpCodes.Box, f.FieldType); g.Emit(OpCodes.Ret); return ((Func<object, object>)m.CreateDelegate(typeof(Func<object, object>)))(o); }
public static void Check(int i, object o, object[] e) { string w = ""; for (int k = 0; k < e.Length; k++) { var f = o.GetType().GetField("f" + k, BindingFlags.Public | BindingFlags.Instance); if (!Equals(Get(f, o), e[k])) w += " f" + k + ":" + f.FieldType.Name; } if (w != "") { bad++; if (Environment.GetEnvironmentVariable("ALL") != null || bad <= 15) Console.WriteLine("WRONG " + i + w); } }
static int Main() { int load = 0;\n''')
for i in L: print_(' try { T%d.Run(); } catch (TypeLoadException e) { load++; if (Environment.GetEnvironmentVariable("ALL") != null) Console.WriteLine("LOAD %d"); }\n'%(i,i))
print_(' Console.WriteLine(bad + " of %d wrong, " + load + " not loadable"); return bad == 0 ? 100 : 101; } }\n'%n)
