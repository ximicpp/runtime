// volatile: Dekker / store buffering + publication + torn reads, methods compiled by the backend
using System; using System.Runtime.CompilerServices; using System.Threading;
unsafe class V { public volatile int a; public long p1,p2,p3,p4,p5,p6,p7,p8; public volatile int b; public long q1,q2,q3,q4,q5,q6,q7,q8; public int x; public long r1,r2,r3,r4,r5,r6,r7,r8; public int y; public volatile V n; public int d; public volatile bool vz; public volatile float vf; public volatile byte vy; public volatile sbyte vs; public volatile short vh; public volatile ushort vu; public volatile char vc; public volatile uint vui; public volatile nint vni; public volatile object vo;
 const MethodImplOptions NI=MethodImplOptions.NoInlining;
 [MethodImpl(NI)] static int S1(V v){ v.a=1; return v.b; }
 [MethodImpl(NI)] static int S2(V v){ v.b=1; return v.a; }
 [MethodImpl(NI)] static int U(V v){ _=v.a; _=v.n; return 1; }
 [MethodImpl(NI)] static int U2(V v){ v.a++; v.b+=v.a; return v.a+v.b; }
 [MethodImpl(NI)] static int All(V v,int k){ v.vz=k>3; v.vf=k*1.5f; v.vy=(byte)k; v.vs=(sbyte)k; v.vh=(short)k; v.vu=(ushort)k; v.vc=(char)k; v.vui=(uint)k; v.vni=k; v.vo=v.n; return (v.vz?1:0)+(int)v.vf+v.vy*3+v.vs*5+v.vh*7+v.vu*11+v.vc*13+(int)v.vui*17+(int)v.vni*19+(v.vo==null?23:29); }
 [MethodImpl(NI)] static int Spin(V v){ int i=0; while(v.a==0) i++; return v.x; }
 [MethodImpl(NI)] static int Rd(V v){ int r=v.a; return r*10+v.x; }
 [MethodImpl(NI)] static void Wr(V v,int k){ v.x=k; v.a=1; }
 static void Main(){ System.Environment.ExitCode = 100; int both=0; var v=new V(); int r1=0,r2=0; var bar=new Barrier(2); int N=300000; 
  int ph=0; var t=new Thread(()=>{ for(int i=0;i<N;i++){ while(Volatile.Read(ref ph)!=i*2+1); r2=S2(v); Volatile.Write(ref ph,i*2+2);} }); t.Start();
  for(int i=0;i<N;i++){ v=new V(); v.n=v; Interlocked.MemoryBarrier(); Volatile.Write(ref ph,i*2+1); r1=S1(v); while(Volatile.Read(ref ph)!=i*2+2); if(r1==0&&r2==0) both++; } t.Join(); ;
  var w=new V{n=new V()}; Console.WriteLine(U(w)+" "+U2(w)+" "+U2(w)); foreach(int k in new[]{0,1,4,127,128,255,256,-1,70000}) Console.WriteLine(All(w,k)); try{ U(null);}catch(NullReferenceException){Console.WriteLine("nre");}
  var z=new V(); var t2=new Thread(()=>{Thread.Sleep(50); Wr(z,42);}); t2.Start(); Console.WriteLine(Spin(z)); t2.Join(); Console.WriteLine(Rd(z)); } }
