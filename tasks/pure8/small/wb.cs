using System; using System.Runtime.CompilerServices;
sealed class O { public long v; public O n; public O(long x){v=x;} }
struct T { public O a; public int b; }
class H { public O f; public T t; public static O s; }
static class P {
 const MethodImplOptions N=MethodImplOptions.NoInlining; static int bad;
 [MethodImpl(N)] static void Arr(O[] a,int i,long v)=>a[i]=new O(v);
 [MethodImpl(N)] static void ArrLoop(O[] a){ for(int i=0;i<a.Length;i++) a[i]=new O(i); }
 [MethodImpl(N)] static void ArrT(T[] a,int i,long v){ a[i].a=new O(v); a[i].b=(int)v; }
 [MethodImpl(N)] static void ArrS(T[] a,int i,long v)=>a[i]=new T{a=new O(v),b=(int)v};
 [MethodImpl(N)] static void Fld(H h,long v)=>h.f=new O(v);
 [MethodImpl(N)] static void FldT(H h,long v)=>h.t=new T{a=new O(v),b=1};
 [MethodImpl(N)] static void Stat(long v)=>H.s=new O(v);
 [MethodImpl(N)] static void Ref(ref O r,long v)=>r=new O(v);
 [MethodImpl(N)] static void Nxt(O o,long v)=>o.n=new O(v);
 [MethodImpl(N)] static object Junk(int n){ object o=null; for(int i=0;i<n;i++) o=new long[6]{-1,-1,-1,-1,-1,-1}; return o; }
 static void Ck(string n,O o,long v){ if(o==null||o.v!=v){ bad++; Console.WriteLine($"{n}: {(o==null?"null":o.v.ToString())}, expected {v}"); } }
 static int Main(){
  var a=new O[64]; var b=new O[64]; var c=new T[64]; var d=new T[64]; var h=new H[16]; for(int i=0;i<16;i++) h[i]=new H(); var r=new O[4]; var o=new O(1);
  for(int i=0;i<3;i++) GC.Collect(); if(GC.GetGeneration(a)!=2) return 2;
  for(int k=0;k<20;k++){
   for(int i=0;i<64;i++) Arr(a,i,k*100+i); GC.Collect(0); Junk(3000); for(int i=0;i<64;i++) Ck("array",a[i],k*100+i);
   ArrLoop(b); GC.Collect(0); Junk(3000); for(int i=0;i<64;i++) Ck("array loop",b[i],i);
   for(int i=0;i<64;i++){ ArrT(c,i,k+i); ArrS(d,i,k-i); } GC.Collect(0); Junk(3000); for(int i=0;i<64;i++){ Ck("field of element",c[i].a,k+i); Ck("struct element",d[i].a,k-i); }
   for(int i=0;i<16;i++){ Fld(h[i],k+i); FldT(h[i],k*i); } Stat(k); Ref(ref r[k&3],k); Nxt(o,k); GC.Collect(0); Junk(3000); for(int i=0;i<16;i++){ Ck("field",h[i].f,k+i); Ck("struct field",h[i].t.a,k*i); } Ck("static",H.s,k); Ck("ref",r[k&3],k); Ck("next",o.n,k);
  }
  Console.WriteLine(bad==0?"ok":"BAD "+bad); return bad==0?100:1; }
}
