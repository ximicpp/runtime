// order: the null check of a boxed Nullable against the evaluation of the arguments
using System; using System.Runtime.CompilerServices;
interface I { int Get(int x); int G2(int x,int y); string Gs(string s); }
struct S:I { public int v; public int w; public int Get(int x)=>v+x; [MethodImpl(P.NI)] public int G2(int x,int y)=>v*100+x*10+y; [MethodImpl(P.NI)] public string Gs(string s)=>s+v; public override string ToString()=>"S"+v; public override int GetHashCode()=>v; public override bool Equals(object o)=>o is S s&&s.v==v; }
struct G<T>:I { public T v; public int w; [MethodImpl(P.NI)] public int Get(int x)=>w+x+typeof(T).Name.Length; [MethodImpl(P.NI)] public int G2(int x,int y)=>w*100+x*10+y; [MethodImpl(P.NI)] public string Gs(string s)=>s+w; }
static class P { public const MethodImplOptions NI=MethodImplOptions.NoInlining; static string log="";
 [MethodImpl(NI)] static int L(string s){ log+=s; return 1; } [MethodImpl(NI)] static int Th(){ log+="t"; throw new InvalidOperationException(); } static int cnt; static int LI(int a){ cnt++; log+="i"; return a; }
 [MethodImpl(NI)] static int A1(S? n)=>((I)n).Get(L("x")); [MethodImpl(NI)] static int A2(S? n)=>((I)n).G2(L("x"),L("y")); [MethodImpl(NI)] static int A3(S? n)=>((I)n).G2(1,Th()); [MethodImpl(NI)] static int A4(S? n,int z)=>((I)n).G2(1,10/z); [MethodImpl(NI)] static int A5(S? n)=>((I)n).G2(LI(1),LI(2)); [MethodImpl(NI)] static string A6(S? n)=>((I)n).Gs("a"+L("z")); [MethodImpl(NI)] static int A7(S? n,int[] a)=>((I)n).G2(a[0]=5,a[1]=6); [MethodImpl(NI)] static int A8(S? n,int[] a){ I i=(I)n; a[0]=9; return i.G2(L("q"),a[0]); } [MethodImpl(NI)] static int A9(S? n)=>((object)n).GetHashCode(); [MethodImpl(NI)] static bool A10(S? n)=>((object)n).Equals(L("e")); [MethodImpl(NI)] static string A11(S? n)=>((object)n).ToString();
 [MethodImpl(NI)] static int B3(G<int>? n)=>((I)n).G2(1,Th()); [MethodImpl(NI)] static int B4(G<string>? n)=>((I)n).G2(1,Th());
 static void T(string n,Func<object> f){ log=""; string r; try{ r=f().ToString(); }catch(Exception e){ r=e.GetType().Name; } Console.WriteLine(n+": "+r+" "+log); }
 static void Main(){ foreach(bool b in new[]{false,true}){ S? n=b?new S{v=3}:null; G<string>? g=b?new G<string>{w=4}:null; G<int>? h=b?new G<int>{w=5}:null; int[] a=new int[2];
  T("A1",()=>A1(n)); T("A2",()=>A2(n)); T("A3",()=>A3(n)); T("A4",()=>A4(n,0)); T("A4b",()=>A4(n,2)); T("A5",()=>A5(n)); T("A6",()=>A6(n)); T("A7",()=>A7(n,a)+"");  T("A7a",()=>a[0]*10+a[1]); a[0]=0; T("A8",()=>A8(n,a)); T("A8a",()=>a[0]); T("A9",()=>A9(n)); T("A10",()=>A10(n)); T("A11",()=>A11(n));
  T("B3",()=>B3(h)); } Environment.ExitCode=100; }
}
