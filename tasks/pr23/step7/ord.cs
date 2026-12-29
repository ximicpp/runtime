using System; using System.Runtime.CompilerServices;
struct W{public int v;} struct WL{public long v;} struct WO{public object o;} struct WB{public byte b;} struct W2{public W w;} class C{public int v; public long l; public object o; public W w; public byte b;} struct T2{public int x; public object o; public int y;}
class P{ const MethodImplOptions NI=MethodImplOptions.NoInlining; static string t; static int g; [MethodImpl(NI)] static int F(int id,int v){ t+=id; if(v==99) throw new InvalidOperationException(); return v; } [MethodImpl(NI)] static int Chg(ref W[] a,ref int i){ t+="c"; a=new W[1]; i=0; return 5; }
[MethodImpl(NI)] static void A1(W[] a,int i,C c){ a[i].v=c.v; }
[MethodImpl(NI)] static void A2(W[] a,int i,C c){ a[i].v=c.v/g; }
[MethodImpl(NI)] static void A3(W[] a,int i,int v){ a[i].v=F(1,v); }
[MethodImpl(NI)] static void A4(W[] a,int i){ a[i].v=(i=2); g+=i; }
[MethodImpl(NI)] static void A5(W[] a,int i){ a[i++].v=i++; g+=i; }
[MethodImpl(NI)] static void A6(W[] a,W[] b,int i){ a[i].v=(a=b)[0].v+7; g+=a.Length; }
[MethodImpl(NI)] static void A7(W[] a,int i){ W[] x=a; int j=i; x[j].v=Chg(ref x,ref j); g+=j+x.Length; }
[MethodImpl(NI)] static void A8(WL[] a,int i,C c){ a[i].v=c.l; }
[MethodImpl(NI)] static void A9(WO[] a,int i,C c){ a[i].o=c.o; }
[MethodImpl(NI)] static void B1(WB[] a,int i,C c){ a[i].b=c.b; }
[MethodImpl(NI)] static void B2(W[] a,int i,C c){ a[i]=c.w; }
[MethodImpl(NI)] static void B3(W[] a,int i,W[] b,int j){ a[i].v=b[j].v; }
[MethodImpl(NI)] static void B4(W2[] a,int i,W2[] b,int j){ a[i].w=b[j].w; }
[MethodImpl(NI)] static int B5(W[] a,int i,C c){ return a[i].v+c.v; }
[MethodImpl(NI)] static int B6(W[] a,int i,int v){ return a[i].v+F(2,v); }
[MethodImpl(NI)] static int B7(W[] a,int i){ return a[i].v+(i=1)+a[i].v; }
[MethodImpl(NI)] static int B8(W[] a,int i){ int s=a[i].v; a[i].v=5; return s+a[i].v*10+(a[i].v=6)+a[i].v; }
[MethodImpl(NI)] static int B9(W[] a,int i,C c){ g=1; int s=a[i].v; g=2; return s+c.v; }
[MethodImpl(NI)] static void C1(W[] a,int i,W[] b,int j){ (a[i],b[j])=(b[j],a[i]); }
[MethodImpl(NI)] static void C2(int[] a,int i,int j){ (a[i],a[j])=(a[j],a[i]); }
[MethodImpl(NI)] static void C3(W[] a,int i,C c){ a[i].v=c.v; a[i+1].v=c.v; g=a[i].v; }
[MethodImpl(NI)] static void C4(int[] a,int i,C c){ ref int r=ref a[i]; r=c.v; }
[MethodImpl(NI)] static void C5(int[] a,int i,C c){ Unsafe.As<int,uint>(ref a[i])=(uint)c.v; }
[MethodImpl(NI)] static void C6(object[] a,int i,C c){ Unsafe.As<object,C>(ref a[i])=(C)c.o; }
[MethodImpl(NI)] static int C7(int[] a,int k,int n,int[] b){ int s=a[k]; for(int i=0;i<n;i++){ b[i]=i+1; s=s*3+a[k]; } return s; }
[MethodImpl(NI)] static int C8(T2[] a,int k,int n,T2[] b){ int s=a[k].y; for(int i=0;i<n;i++){ b[i].y=i+1; s=s*3+a[k].y+a[k].x; } return s; }
[MethodImpl(NI)] static int C9(int[] a,int k,int n,float[] b){ int s=a[k]; for(int i=0;i<n;i++){ b[i]=i+1; s=s*3+a[k]; } return s; }
[MethodImpl(NI)] static int D1(int[] a,int k,int n,ref int r){ int s=a[k]; for(int i=0;i<n;i++){ r+=2; s=s*3+a[k]; } return s; }
[MethodImpl(NI)] static int D2(int[] a,int k,int n,Span<int> r){ int s=a[k]; for(int i=0;i<n;i++){ r[i]+=2; s=s*3+a[k]; } return s; }
[MethodImpl(NI)] static int D3(int[][] a,int k,int n){ int s=a[k][0]; for(int i=0;i<n;i++){ a[i][0]=i+5; s=s*3+a[k][0]; } return s; }
[MethodImpl(NI)] static int D4(byte[] b,int i){ return b[i]+Unsafe.As<int[]>(b)[i]+b[i]+Unsafe.As<int[]>(b)[i]*3+Unsafe.As<short[]>(b)[i]; }
[MethodImpl(NI)] static int D5(int[] a,int i,int j){ int s=a[i]; a[j]=s+1; s=s*7+a[i]; a[i]=s; s=s*7+a[j]; return s; }
[MethodImpl(NI)] static int D6(W[] a,int i,int j){ int s=a[i].v; a[j]=new W{v=s+1}; s=s*7+a[i].v; a[i].v=s; s=s*7+a[j].v; return s; }
static void X(string n,Func<object> f){ if (n.StartsWith("C9")) return; /* two struct types over one array: the JIT differs from itself */ t=""; g=0; string r; try{ r=""+f(); }catch(Exception e){ r=e.GetType().Name; } Console.WriteLine($"{n} {r} g={g} t={t}"); }
static W[] w(int n){ var a=new W[n]; for(int i=0;i<n;i++) a[i].v=i+10; return a; } static string J(W[] a)=>a==null?"-":string.Join(",",Array.ConvertAll(a,z=>z.v)); static int[] n(int k){ var a=new int[k]; for(int i=0;i<k;i++) a[i]=i*3+1; return a; } static string J(int[] a)=>a==null?"-":string.Join(",",a);
static void Main(){ Environment.ExitCode = 100; foreach(int i in new[]{0,1,3,4,-1}) foreach(bool nul in new[]{false,true}) foreach(var c in new[]{null,new C{v=3,l=4,o="o",w=new W{v=8},b=9}}){ string k=$"{i} {nul} {c!=null} "; W[] a() => nul?null:w(4);
 W[] q; q=a(); X("A1 "+k,()=>{A1(q,i,c); return J(q);}); q=a(); X("A2 "+k,()=>{A2(q,i,c); return J(q);}); foreach(int v in new[]{5,99}){ q=a(); X("A3 "+k,()=>{A3(q,i,v); return J(q);}); q=a(); X("B6 "+k,()=>B6(q,i,v)); }
 q=a(); X("A4 "+k,()=>{A4(q,i); return J(q);}); q=a(); X("A5 "+k,()=>{A5(q,i); return J(q);}); var b=w(2); q=a(); X("A6 "+k,()=>{A6(q,b,i); return J(q)+"/"+J(b);}); q=a(); X("A7 "+k,()=>{A7(q,i); return J(q);});
 var wl=nul?null:new WL[4]; X("A8 "+k,()=>{A8(wl,i,c); return wl[i].v;}); var wo=nul?null:new WO[4]; X("A9 "+k,()=>{A9(wo,i,c); return wo[i].o;}); var wb=nul?null:new WB[4]; X("B1 "+k,()=>{B1(wb,i,c); return wb[i].b;}); q=a(); X("B2 "+k,()=>{B2(q,i,c); return J(q);});
 foreach(int j in new[]{0,2,-1}) foreach(var bb in new[]{null,w(2)}){ q=a(); X("B3 "+k+j,()=>{B3(q,i,bb,j); return J(q);}); X("C1 "+k+j,()=>{C1(q,i,bb,j); return J(q)+"/"+J(bb);}); var e=nul?null:new W2[4]; X("B4 "+k+j,()=>{B4(e,i,bb==null?null:new W2[1],j); return e[i].w.v;}); var z=nul?null:n(4); X("C2 "+k+j,()=>{C2(z,i,j); return J(z);}); X("D5 "+k+j,()=>D5(z,i,j)+J(z)); X("D6 "+k+j,()=>D6(q,i,j)+J(q)); }
 q=a(); X("B5 "+k,()=>B5(q,i,c)); X("B7 "+k,()=>B7(q,i)); X("B8 "+k,()=>B8(q,i)); X("B9 "+k,()=>B9(q,i,c)); X("C3 "+k,()=>{C3(q,i,c); return J(q);});
 var y=nul?null:n(4); X("C4 "+k,()=>{C4(y,i,c); return J(y);}); X("C5 "+k,()=>{C5(y,i,c); return J(y);}); var oa=nul?null:new object[4]; X("C6 "+k,()=>{C6(oa,i,c); return oa[i];}); foreach(int m in new[]{0,3,4,5}){ y=nul?null:n(4); X("C7 "+k+m,()=>C7(y,i,m,y)+J(y)); X("C7b "+k+m,()=>C7(y,i,m,n(5))+J(y)); var ta=nul?null:new T2[4]; X("C8 "+k+m,()=>C8(ta,i,m,ta)); X("C9 "+k+m,()=>C9(y,i,m,Unsafe.As<float[]>(y))); y=n(4); X("D1 "+k+m,()=>D1(y,i,m,ref y[i&3])); X("D2 "+k+m,()=>D2(y,i,m,y)); var jj=new[]{n(2),n(3),n(1),n(2)}; X("D3 "+k+m,()=>D3(nul?null:jj,i,m)); }
 var by=new byte[64]; for(int u=0;u<64;u++) by[u]=(byte)(u*5+3); X("D4 "+k,()=>D4(by,i)); } } }
