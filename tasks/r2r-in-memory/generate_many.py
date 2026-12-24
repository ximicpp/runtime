"""generate_many.py <output> <native library with abs and atoi>: C# code with 100 different items for each kind of first execution"""
import sys
N=100
o=[];g=[]
o.append('''#pragma warning disable
using System;using System.Collections.Generic;using System.Linq;using System.Linq.Expressions;using System.Reflection;using System.Reflection.Emit;using System.Runtime;using System.Runtime.CompilerServices;using System.Runtime.InteropServices;using System.Runtime.Intrinsics;using System.Numerics;using System.Text.Json;using System.Threading.Tasks;using System.Diagnostics;using System.Text.RegularExpressions;
public static class Sink{public static long V;public static object O;}
[AttributeUsage(AttributeTargets.All)]public class TagAttribute:Attribute{public int X;public TagAttribute(int x){X=x;}}
''')
def grp(name,decl,call,n=N,pre=''):
    for i in range(n): o.append(decl.replace('$',str(i)))
    # a separate method for each 10 calls keeps the size of the caller realistic
    b=[]
    for k in range(0,n,10):
        o.append(f'static class G_{name}_{k}{{[MethodImpl(MethodImplOptions.NoInlining)]public static void R(){{'+pre+''.join(call.replace('$',str(i)) for i in range(k,min(n,k+10)))+'}}')
        b.append(f'G_{name}_{k}.R();')
    o.append(f'static class GG_{name}{{public static void R(){{{"".join(b)}}}}}'); g.append((name,n))
NI='[MethodImpl(MethodImplOptions.NoInlining)]'
grp('static_small','static class A$ {'+NI+'public static int M(int x)=>x*$+(x>>3);}','Sink.V+=A$.M(3);')
grp('static_medium','static class B$ {'+NI+'public static int M(int[] a,int k){int s=$,m=int.MinValue;for(int i=0;i<a.Length;i++){int v=a[i];if((v&1)==0)s+=v*k;else if(v>m)m=v;else s-=v;if(s>1000000)s%=9973;}switch(k&7){case 0:s+=1;break;case 1:s+=m;break;case 2:s^=m;break;case 3:s-=$;break;default:s*=3;break;}for(int j=0;j<4;j++){s+=a[j]*j;if(s<0)s=-s;}return s+m;}}','Sink.V+=B$.M(d,$);',pre='var d=new int[]{1,2,3,4,5,6,7,8};')
grp('new_class','class C$ {int a,b;string s;public C$(int x){a=x;b=x+$;s="c";}'+NI+'public int M()=>a+b+s.Length;}','Sink.V+=new C$(1).M();')
grp('static_ctor','static class D$ {static readonly int[] T=new int[]{1,2,3,$};static readonly Dictionary<int,int> Q=new(){{1,$}};static D$(){Sink.V+=T.Length;}'+NI+'public static int M()=>T[3]+Q[1];}','Sink.V+=D$.M();')
grp('string_literal','static class E$ {'+NI+'public static string M()=>"literal number $";}','Sink.V+=E$.M().Length;')
grp('virtual_call','abstract class FB$ {public abstract int M(int x);}sealed class F$:FB$ {'+NI+'public override int M(int x)=>x+$;}static class FF$ {'+NI+'public static int R(FB$ b)=>b.M(2);}','Sink.V+=FF$.R(new F$());')
grp('interface_call','interface IG$ {int M(int x);}sealed class Gi$:IG$ {'+NI+'public int M(int x)=>x+$;}static class GF$ {'+NI+'public static int R(IG$ b)=>b.M(2);}','Sink.V+=GF$.R(new Gi$());')
grp('lambda','static class H$ {'+NI+'public static int M(int k){Func<int,int> f=x=>x+k+$;return f(2);}}','Sink.V+=H$.M(1);')
grp('generic_method_struct','struct J$ {public int A,B;}','Sink.V+=GenM.M<J$>(new J$());')
o.append('static class GenM{'+NI+'public static int M<T>(T v){return typeof(T).IsValueType?1:2;}'+NI+'public static int R<T>(T v)where T:class{var l=new T[2];l[0]=v;return l.Length+(l[0] is T?1:0);}}')
grp('generic_method_ref','class K$ {public int A;}','Sink.V+=GenM.R<K$>(new K$());')
grp('list_of_struct','struct L$ {public int A,B;}static class LL$ {'+NI+'public static int M(){var l=new List<L$>();for(int i=0;i<4;i++)l.Add(new L$ {A=i});int s=0;foreach(var e in l)s+=e.A;return s;}}','Sink.V+=LL$.M();')
grp('list_of_class','class M$ {public int A,B;}static class MM$ {'+NI+'public static int M(){var l=new List<M$>();for(int i=0;i<4;i++)l.Add(new M$ {A=i});int s=0;foreach(var e in l)s+=e.A;return s;}}','Sink.V+=MM$.M();')
grp('dict_struct_key','struct N$:IEquatable<N$> {public int A;public bool Equals(N$ o)=>A==o.A;public override int GetHashCode()=>A;}static class NN$ {'+NI+'public static int M(){var l=new Dictionary<N$,int>();for(int i=0;i<4;i++)l[new N$ {A=i}]=i;return l.TryGetValue(new N$ {A=2},out var v)?v:0;}}','Sink.V+=NN$.M();')
grp('linq_struct','struct O$ {public int A;}static class OO$ {'+NI+'public static int M(){var a=new O$[4];return a.Where(x=>x.A>=0).Select(x=>x.A+$).Sum();}}','Sink.V+=OO$.M();')
grp('async_sync_completed','static class P$ {'+NI+'public static async Task<int> M(int x){await Task.CompletedTask;return x+$;}}','Sink.V+=P$.M(1).Result;')
grp('iterator','static class Q$ {'+NI+'public static IEnumerable<int> M(int x){yield return x;yield return $;}}','foreach(var e in Q$.M(1))Sink.V+=e;')
grp('record_struct_equality','record struct R$(int A,string B);static class RR$ {'+NI+'public static bool M()=>new R$(1,"a")==new R$(1,"b");}','Sink.V+=RR$.M()?1:0;')
grp('interpolation_struct','struct S$ {public int A;public override string ToString()=>"s$";}static class SS$ {'+NI+'public static string M(S$ s)=>$"v {s} e";}'.replace('$"','\x01"'),'Sink.V+=SS$.M(default).Length;')
grp('throw_catch','static class T$ {'+NI+'public static int M(int x){try{if(x>0)throw new InvalidOperationException();return 0;}catch(InvalidOperationException){return $;}}}','Sink.V+=T$.M(1);')
grp('enum_tostring','enum U$ {A,B,C}','Sink.V+=U$.B.ToString().Length;')
grp('attribute_read','[Tag($)]class V$ {}','Sink.V+=typeof(V$).GetCustomAttribute<TagAttribute>().X;')
grp('activator','class W$ {public int A=$;}static class WW{'.replace('static class WW{','')+'','Sink.V+=((W$)Activator.CreateInstance(typeof(W$))).A;')
grp('reflection_invoke_3x','static class X$ {public static int M(int a)=>a+$;}','{var m=typeof(X$).GetMethod("M");var p=new object[]{1};for(int i=0;i<3;i++)Sink.V+=(int)m.Invoke(null,p);}')
grp('json_serialize','public class Y$ {public int A{get;set;}=$;public string B{get;set;}="b";}','Sink.V+=JsonSerializer.Serialize(new Y$()).Length;',n=50)
grp('dynamic_method','','{var m=new DynamicMethod("d$",typeof(int),new[]{typeof(int)});var il=m.GetILGenerator();il.Emit(OpCodes.Ldarg_0);il.Emit(OpCodes.Ldc_I4,$);il.Emit(OpCodes.Add);il.Emit(OpCodes.Ret);Sink.V+=((Func<int,int>)m.CreateDelegate(typeof(Func<int,int>)))(1);}')
grp('expression_compile','','{Expression<Func<int,int>> e=x=>x*2+$;Sink.V+=e.Compile()(1);}',n=50)
grp('pinvoke_blittable','static class Z$ {[DllImport("@LIB@",EntryPoint="abs")]public static extern int M(int x);}','Sink.V+=Z$.M(-1);')
grp('pinvoke_string','static class AA$ {[DllImport("@LIB@",EntryPoint="atoi",CharSet=CharSet.Ansi)]public static extern int M(string x);}','Sink.V+=AA$.M("12");')
grp('delegate_marshal','[UnmanagedFunctionPointer(CallingConvention.Cdecl)]delegate int AB$(int x);','{AB$ q=x=>x+$;Sink.V+=(long)Marshal.GetFunctionPointerForDelegate(q)&1;GC.KeepAlive(q);}')
grp('aggressive_opt','static class AC$ {[MethodImpl(MethodImplOptions.NoInlining|MethodImplOptions.AggressiveOptimization)]public static int M(int x)=>x*$+(x>>3);}','Sink.V+=AC$.M(3);')
grp('vector_t','static class AD$ {'+NI+'public static int M(int[] a)=>Vector.Sum(new Vector<int>(a)*$);}','Sink.V+=AD$.M(d);',pre='var d=new int[16];')
grp('vector128','static class AE$ {'+NI+'public static int M(int[] a)=>Vector128.Sum(Vector128.LoadUnsafe(ref a[0])*$);}','Sink.V+=AE$.M(d);',pre='var d=new int[16];')
grp('thread_static','static class AF$ {[ThreadStatic]static int T;[ThreadStatic]static object U;'+NI+'public static int M(){U??="x";return ++T;}}','Sink.V+=AF$.M();')
grp('generic_virtual','class AG$ {public virtual int M<T>(T v)=>$+1;}class AH$:AG$ {public override int M<T>(T v)=>$+2;}static class AI$ {'+NI+'public static int R(AG$ g)=>g.M<string>("a")+g.M<int>(1);}','Sink.V+=AI$.R(new AH$());')
grp('regex_compiled','','Sink.V+=new Regex("a+b[0-9]{$,}c",RegexOptions.Compiled).IsMatch("aab123c")?1:0;',n=20)
o.append('''public static class Many{
 static readonly (string,int,Action)[] G=new (string,int,Action)[]{'''+','.join(f'("{a}",{n},GG_{a}.R)' for a,n in g)+'''};
 public static string Run(){var r=new List<string>();foreach(var(name,count,run)in G){long c=JitInfo.GetCompiledMethodCount(true);Sink.V=0;run();long first=Sink.V;c=JitInfo.GetCompiledMethodCount(true)-c;Sink.V=0;run();r.Add($"kind {name} {count} compiled {c} results {first} {Sink.V}");}
  return string.Join("\\n",r);}
}''')
open(sys.argv[1],'w').write('\n'.join(o).replace('\x01','$').replace('@LIB@',sys.argv[2]))
