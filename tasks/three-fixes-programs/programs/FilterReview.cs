// Checks the fix of dotnet/runtime#137662. Not part of a pull request. Filters whose values live only in slots of the filter frame while a moving GC runs
using System;using System.Collections.Generic;using System.Runtime.CompilerServices;using System.Threading;
class Box{public int V;public Box N;public Box(int v){V=v;}}
struct Two{public Box A;public long L;public Box B;}
ref struct Rs{public ref int R;public Span<int> S;public Box K;}
static class P{
 static int bad;static volatile bool stop;static object sink;
 [MethodImpl(MethodImplOptions.NoInlining)] static void Junk(){for(int i=0;i<40;i++)sink=new byte[200+i];GC.Collect(i++%7==0?2:0,GCCollectionMode.Forced,true,true);for(int i=0;i<40;i++)sink=new Box(-99);} static int i;
 [MethodImpl(MethodImplOptions.NoInlining)] static Box Mk(int v){return new Box(v){N=new Box(v+1)};}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Chk(string w,Box b,int v){Junk();if(b==null||b.V!=v||b.N==null||b.N.V!=v+1){Interlocked.Increment(ref bad);Console.WriteLine("BAD "+w);}return true;}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Chk2(string w,Box a,Box b,int v,bool r=true){Junk();return Chk(w,a,v)&Chk(w,b,v+5)&r;}
 [MethodImpl(MethodImplOptions.NoInlining)] static ref int Ref(int[] a,int k){Junk();return ref a[k];}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Num(string w,int a,int b){if(a!=b){Interlocked.Increment(ref bad);Console.WriteLine("BAD "+w+" "+a+" "+b);}return true;}
 [MethodImpl(MethodImplOptions.NoInlining)] static Two MkT(int v)=>new Two{A=Mk(v),L=v,B=Mk(v+5)};
 [MethodImpl(MethodImplOptions.NoInlining)] static bool ChkT(string w,Two t,int v){Junk();return Chk2(w,t.A,t.B,v)&Num(w,(int)t.L,v);}
 static bool C(int n)=>n%2==0;
 static void Throw(int n)=>throw new InvalidOperationException(""+n);
 static void Cond(int n){Box p=Mk(n+100);try{Throw(n);}catch(Exception e)when(Chk2("cond",C(n)?Mk(n):Mk(n),C(n+1)?Mk(n+5):Mk(n+5),n)&&Chk("parent",p,n+100)&&e.Message==""+n){Chk("after",p,n+100);}}
 static void Struct(int n){try{Throw(n);}catch(Exception)when(ChkT("struct",C(n)?MkT(n):MkT(n),n)){}}
 static void SwitchF(int n){try{Throw(n);}catch(Exception e)when(Chk("switch",(n%4)switch{0=>Mk(n),1=>e is null?null:Mk(n),2=>Mk(n),_=>Mk(n)}??Mk(-1),n)){}}
 static void Byref(int n){try{Throw(n);}catch(Exception)when(BR(ref C(n)?ref Ref(new[]{n,n+1,n+2},1):ref Ref(new[]{0,0,n+1},2),n)){}}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool BR(ref int r,int n){Junk();return Num("byref",r,n+1);}
 static void Nested(int n){try{try{Throw(n);}catch(Exception)when(Chk("n1",C(n)?Mk(n):Mk(n),n)&&Inner(n)&&false){}}catch(Exception)when(Chk("n2",C(n)?Mk(n+3):Mk(n+3),n+3)){}}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Inner(int n){Box k=Mk(n+50);try{Cond(n);Struct(n);Throw(n);}catch(Exception)when(Chk("inner",C(n)?Mk(n):k,C(n)?n:n+50)&&Chk("inner2",C(n)?k:Mk(n),C(n)?n+50:n)){}return Chk("k",k,n+50);}
 static void ThrowingFilter(int n){try{try{Throw(n);}catch(Exception)when(Chk("tf",C(n)?Mk(n):Mk(n),n)&&Boom(C(n)?Mk(n):Mk(n))){}}catch(InvalidOperationException)when(Chk("tf2",C(n)?Mk(n):Mk(n),n)){}}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Boom(Box b){Junk();throw new Exception();}
 static void Rethrow(int n){try{try{Throw(n);}catch(Exception)when(Chk("r1",C(n)?Mk(n):Mk(n),n)){Junk();throw;}finally{Box q=C(n)?Mk(n):Mk(n);Chk("fin",q,n);}}catch(Exception)when(Chk("r2",C(n)?Mk(n):Mk(n),n)){}}
 static void Loop(int n){for(int j=0;j<3;j++){Box q=Mk(j);try{Throw(n);}catch(Exception)when(Chk("loop",C(j)?Mk(n+j):Mk(n+j),n+j)&&Chk("lq",q,j)&&(q=C(n)?Mk(j+9):Mk(j+9))!=null){Chk("q2",q,j+9);}}}
 static void Gen<T>(int n,T x)where T:class{try{Throw(n);}catch(Exception)when(Chk("gen",(C(n)?(T)(object)Mk(n):(T)(object)Mk(n))as Box,n)&&typeof(T)!=null&&x!=null){}}
 static void Deep(int n,int d){Box k=Mk(d);try{if(d==0)Throw(n);else Deep(n,d-1);}catch(Exception)when(Chk2("deep",C(n+d)?Mk(d):Mk(d),C(d)?Mk(d+5):Mk(d+5),d)&&d==6){Chk("dk",k,d);}}
 static void Span(int n){Span<int> s=new int[]{n,n+1};try{Throw(n);}catch(Exception)when(Sp(C(n)?Ms(n):Ms(n),n)){}Num("s",s[1],n+1);}
 [MethodImpl(MethodImplOptions.NoInlining)] static Span<int> Ms(int n){Junk();return new int[]{1,n,3}.AsSpan(1);}
 [MethodImpl(MethodImplOptions.NoInlining)] static bool Sp(Span<int> s,int n){Junk();return Num("span",s[0],n)&Num("span2",s[1],3);}
 static void CallFilter(int n){Func<int,bool> f=k=>Chk("lam",C(k)?Mk(k):Mk(k),k);try{Throw(n);}catch(Exception)when(f(n)&&(C(n)?f:(z=>Chk("lam2",C(z)?Mk(z):Mk(z),z)))(n)){}}
 static void All(int n){Cond(n);Struct(n);SwitchF(n);Byref(n);Nested(n);ThrowingFilter(n);Rethrow(n);Loop(n);Gen<object>(n,"");Gen<Box>(n,Mk(1));Deep(n,6);Span(n);CallFilter(n);}
 static int Main(string[] a){int R=int.Parse(a[0]),T=int.Parse(a[1]);var g=new Thread(()=>{while(!stop){sink=new byte[5000];GC.Collect(0);Thread.Sleep(1);}}){IsBackground=true};if(T>1)g.Start();
  var ts=new List<Thread>();for(int t=0;t<T;t++){var x=new Thread(()=>{for(int n=0;n<R;n++)All(n);});ts.Add(x);x.Start();}foreach(var x in ts)x.Join();stop=true;Console.WriteLine(bad==0?"all right":"bad "+bad);return bad==0?100:101;}}
