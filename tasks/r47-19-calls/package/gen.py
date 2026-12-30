import random,sys
random.seed(int(sys.argv[1]) if len(sys.argv)>1 else 1); import os; N=int(os.environ.get("N","240"))
A=['int','long','byte','sbyte','short','bool','char','uint','float','double','string','object','S4','S3','F1','F2','F3','F4','D1','D2','LL','LD','DL','FI','LF','RI','ReadOnlySpan<int>','S24','Vector128<int>','decimal','E8','P','C16','R24','VV','D3','D4','Vector64<int>','Vector3','Vector4','Matrix4x4','Vector256<int>','Int128','int?','V3']
W=[8,6,2,2,2,2,2,2,6,6,5,3,2,1,2,2,3,2,1,2,2,2,2,2,2,2,3,1,1,1,1,1,1,4,2,2,2,2,3,3,2,2,2,2,1]
R=['void']*4+['int','long','byte','sbyte','short','ushort','bool','char','float','double','string','S4','S3','F1','F2','F3','F4','D1','D2','LL','LD','DL','FI','LF','RI','S24','decimal','Vector128<int>','E8','C16','R24','R24','VV','VV','D3','D4','Vector64<int>','Vector3','Vector4','Matrix4x4','Vector256<int>','Int128','int?','V3']
STR='''
public struct S4{public int a;} public struct S3{public byte a,b,c;} public struct F1{public float a;} public struct F2{public float a,b;} public struct F3{public float a,b,c;} public struct F4{public float a,b,c,d;}
public struct D1{public double a;} public struct D2{public double a,b;} public struct LL{public long a,b;} public struct LD{public long a;public double b;} public struct DL{public double a;public long b;} public struct FI{public float a;public int b;}
public struct LF{public long a;public float b;} public struct RI{public string a;public int b;} public struct S24{public long a,b;public int c;} public enum E8:short{X=-3} public struct P{public int a;public byte b;} public struct C16{public char a;public short b;public long c;} public struct R24{public string a;public long b;public object c;} public struct VV{public Vector128<int> a,b;} public struct V3{public Vector128<int> a,b,c;} public struct D3{public double a,b,c;} public struct D4{public double a,b,c,d;}
'''
F={'S4':'a','S3':'abc','F1':'a','F2':'ab','F3':'abc','F4':'abcd','D1':'a','D2':'ab','LL':'ab','LD':'ab','DL':'ab','FI':'ab','LF':'ab','RI':'ab','S24':'abc','P':'ab','C16':'abc','R24':'abc','VV':'ab','V3':'abc','D3':'abc','D4':'abcd'}
FT={'S4':['int'],'S3':['byte']*3,'F1':['float'],'F2':['float']*2,'F3':['float']*3,'F4':['float']*4,'D1':['double'],'D2':['double']*2,'LL':['long']*2,'LD':['long','double'],'DL':['double','long'],'FI':['float','int'],'LF':['long','float'],'RI':['string','int'],'S24':['long','long','int'],'P':['int','byte'],'C16':['char','short','long'],'R24':['string','long','object'],'VV':['Vector128<int>']*2,'V3':['Vector128<int>']*3,'D3':['double']*3,'D4':['double']*4}
prims=['int','long','byte','sbyte','short','ushort','bool','char','uint','float','double','string','object','decimal']
def mix(cls):
    o=['public static class %s{ public static long H; '%cls]
    for t in ['int','long','byte','sbyte','short','ushort','char','uint']: o.append('[MethodImpl(MethodImplOptions.NoInlining)] public static void M(%s v){H=H*31+(long)v;}'%t)
    o.append('public static void M(bool v){H=H*31+(v?7:3);} public static void M(float v){H=H*31+BitConverter.SingleToInt32Bits(v);} public static void M(double v){H=H*31+BitConverter.DoubleToInt64Bits(v);}')
    o.append('public static void M(string v){H=H*31+(v==null?1:v.Length*100+v[0]);} public static void M(object v){H=H*31+(v==null?1:(v is int[] x?x[0]:-1));} public static void M(decimal v){H=H*31+(long)(v*100);}')
    o.append('public static void M(E8 v){H=H*31+(int)v;} public static void M(ReadOnlySpan<int> v){H=H*31+v.Length; for(int i=0;i<v.Length;i++)H=H*31+v[i];} public static void M(Vector128<int> v){H=H*31+v[0]; H=H*31+v[3];} public static void M(Vector64<int> v){H=H*31+v[0]; H=H*31+v[1];} public static void M(Vector256<int> v){for(int i=0;i<8;i++)H=H*31+v[i];} public static void M(Vector3 v){M(v.X);M(v.Y);M(v.Z);} public static void M(Vector4 v){M(v.X);M(v.Y);M(v.Z);M(v.W);} public static void M(Matrix4x4 v){M(v.M11);M(v.M23);M(v.M32);M(v.M44);M(v.M14);} public static void M(Int128 v){M((long)v);M((long)(v>>64));} public static void M(int? v){M(v.HasValue);M(v.GetValueOrDefault());}')
    for t in F: o.append('public static void M(%s v){%s}'%(t,''.join('M(v.%s);'%f for f in F[t])))
    o.append('}'); return '\n'.join(o)
def val(t):
    r=random
    if t=='bool': return r.choice(['true','false'])
    if t=='byte': return '(byte)%d'%r.randrange(256)
    if t=='sbyte': return '(sbyte)(%d)'%r.randrange(-128,128)
    if t=='short': return '(short)(%d)'%r.randrange(-32768,32768)
    if t=='ushort': return '(ushort)%d'%r.randrange(65536)
    if t=='char': return '(char)%d'%r.randrange(1,65536)
    if t=='int': return '(%d)'%r.choice([-1,-2147483647,r.randrange(-10**9,10**9)])
    if t=='uint': return '%du'%r.randrange(2**32)
    if t=='long': return '(%dL)'%r.randrange(-2**62,2**62)
    if t=='float': return '(%sf)'%(r.randrange(-10**6,10**6)/64)
    if t=='double': return '(%s)'%(r.randrange(-10**9,10**9)/1024)
    if t=='decimal': return '(%s.25m)'%r.randrange(10**9)
    if t=='string': return 'new string(\'%s\',%d)'%(r.choice('abcxyz'),r.randrange(1,30))
    if t=='object': return r.choice(['null','new int[]{%d}'%r.randrange(99999)])
    if t=='E8': return '(E8)(%d)'%r.randrange(-30000,30000)
    if t=='ReadOnlySpan<int>': return 'new int[]{%s}'%','.join(str(r.randrange(10**6)) for _ in range(r.randrange(1,5)))
    if t=='Vector128<int>': return 'Vector128.Create(%d,%d,%d,%d)'%tuple(r.randrange(10**8) for _ in range(4))
    if t=='Vector64<int>': return 'Vector64.Create(%d,%d)'%tuple(r.randrange(10**8) for _ in range(2))
    if t=='Vector256<int>': return 'Vector256.Create(%s)'%','.join(str(r.randrange(10**8)) for _ in range(8))
    if t in('Vector3','Vector4','Matrix4x4'): return 'new %s(%s)'%(t,','.join(val('float') for _ in range({'Vector3':3,'Vector4':4,'Matrix4x4':16}[t])))
    if t=='Int128': return 'new Int128(%dul,%dul)'%(r.randrange(2**64),r.randrange(2**64))
    if t=='int?': return r.choice(['(int?)null','(int?)%d'%r.randrange(10**8)])
    return 'new %s{%s}'%(t,','.join('%s=%s'%(f,val(x)) for f,x in zip(F[t],FT[t])))
U='using System;using System.Runtime.CompilerServices;using System.Runtime.Intrinsics;using System.Numerics;\n'
lib=[U,STR,mix('L')+'\npublic static class LG{}']; m=[];I=[];AB=[];body=[];calls=[]
sig=[]
for k in range(N):
    n=random.choice([0,1,1,2,2,3,3,4,5,6,7,9]); a=random.choices(A,W,k=n); r=random.choice(R); sig.append((a,r))
    ps=','.join('%s a%d'%(t,i) for i,t in enumerate(a)); rv=val(r) if r!='void' else ''
    b='{L.H=%d;%s%s%s return %s;}'%(k,'L.G();' if k%4==1 else '',''.join('L.M(a%d);'%i for i in range(n)),'if(L.Throw)throw new InvalidOperationException();',rv)
    ni='[MethodImpl(MethodImplOptions.NoInlining)]'
    I.append('%s V%d(%s);'%(r,k,ps)); AB.append('public abstract %s A%d(%s);'%(r,k,ps))
    body.append('%s public virtual %s V%d(%s)%s %s public override %s A%d(%s)%s %s public static %s S%d(%s)%s %s public %s I%d(%s)%s'%(ni,r,k,ps,b,ni,r,k,ps,b,ni,r,k,ps,b,ni,r,k,ps,b))
    lib.append('public delegate %s DG%d(%s);'%(r,k,ps))
    vs=[val(t) for t in a]; an=['x%d'%i for i in range(n)]
    dec=''.join('%s x%d=%s;'%(t,i,v) for i,(t,v) in enumerate(zip(a,vs)))
    exp='T.H=%d;%s long e=T.H;'%(k,''.join('T.M(%s);'%x for x in an))
    def chk(c,w):
        if r=='void': return 'L.H=0; %s(%s); if(L.H!=e)Prog.Bad(%d,"%s");'%(c,','.join(an),k,w)
        rx='T.H=0;T.M((%s)(%s)); long g%s=T.H;'%(r,rv,w)
        return 'L.H=0; {var r=%s(%s); if(L.H!=e)Prog.Bad(%d,"%s"); %s T.H=0;T.M(r); if(T.H!=g%s)Prog.Bad(%d,"%s result");}'%(c,','.join(an),k,w,rx,w,k,w)
    calls.append('[MethodImpl(MethodImplOptions.NoInlining)] static void C%d(C c,IF f,AC b,DG%d d,DG%d s,int late){int before=0x1234567;long guard=0x1122334455667788; %s object keep=new int[]{%d}; %s for(int q=0;q<3;q++){ %s } if(before!=0x1234567||guard!=0x1122334455667788||((int[])keep)[0]!=%d)Prog.Bad(%d,"locals"); if(late==1){try{L.Throw=true;f.V%d(%s);Prog.Bad(%d,"no throw");}catch(InvalidOperationException){}finally{L.Throw=false;}} }'%(k,k,k,dec,k,exp,
        ' '.join([chk('f.V%d'%k,'iface'),chk('b.A%d'%k,'virt'),chk('d','deleg'),chk('s','static_deleg'),chk('C.S%d'%k,'stat'),chk('c.I%d'%k,'inst')]),k,k,k,','.join(an),k))
lib+=['public interface IF{%s}'%'\n'.join(I),'public abstract class AC{%s}'%'\n'.join(AB),'public class C:AC,IF{%s}'%'\n'.join(body)]
s='\n'.join(lib).replace('public static long H;','public static long H; public static bool Throw; static object s_g; [MethodImpl(MethodImplOptions.NoInlining)] public static void G(){for(int i=0;i<200;i++){var a=new int[8+i%5];Array.Fill(a,0x7f7f7f7f);s_g=a;} GC.Collect(2,GCCollectionMode.Forced,true,true); for(int i=0;i<200;i++){var a=new int[8+i%5];Array.Fill(a,0x7f7f7f7f);s_g=a;}}',1); open('lib.cs','w').write(s)
main='''static class Prog{ static int bad; public static void Bad(int k,string w){ if(bad++<20)Console.WriteLine("BAD "+k+" "+w);} 
%s
static int Main(){ var c=new C(); for(int r=0;r<ROUNDS;r++){ int late=r==ROUNDS-1?1:0;
%s
if(r==ROUNDS/3)System.Threading.Thread.Sleep(300);} Console.WriteLine(bad==0?"PASSED":"FAILED "+bad); return bad==0?100:1;} }'''%('\n'.join(calls),'\n'.join('C%d(c,c,c,c.I%d,C.S%d,late);'%(k,k,k) for k in range(N)))
open('main.cs','w').write(U+mix('T')+main.replace('ROUNDS',os.environ.get('ROUNDS','60')))
