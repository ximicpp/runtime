using System; using System.Runtime.CompilerServices;
static class P {
 const MethodImplOptions N=MethodImplOptions.NoInlining; static int bad;
 static void Eq(string n,int a,int b){ if(a!=b){ bad++; Console.WriteLine($"{n}: {a}, expected {b}"); } }
 [MethodImpl(N)] static bool Lt(double x,double y)=>x<y; [MethodImpl(N)] static bool Le(double x,double y)=>x<=y; [MethodImpl(N)] static bool Gt(double x,double y)=>x>y; [MethodImpl(N)] static bool Ge(double x,double y)=>x>=y;
 [MethodImpl(N)] static bool Nlt(double x,double y)=>!(x<y); [MethodImpl(N)] static bool Nle(double x,double y)=>!(x<=y); [MethodImpl(N)] static bool Ngt(double x,double y)=>!(x>y); [MethodImpl(N)] static bool Nge(double x,double y)=>!(x>=y);
 [MethodImpl(N)] static bool Eqq(double x,double y)=>x==y; [MethodImpl(N)] static bool Ne(double x,double y)=>x!=y;
 [MethodImpl(N)] static bool Ltf(float x,float y)=>x<y; [MethodImpl(N)] static bool Lef(float x,float y)=>x<=y; [MethodImpl(N)] static bool Gtf(float x,float y)=>x>y; [MethodImpl(N)] static bool Gef(float x,float y)=>x>=y;
 [MethodImpl(N)] static bool Nltf(float x,float y)=>!(x<y); [MethodImpl(N)] static bool Nlef(float x,float y)=>!(x<=y); [MethodImpl(N)] static bool Ngtf(float x,float y)=>!(x>y); [MethodImpl(N)] static bool Ngef(float x,float y)=>!(x>=y);
 [MethodImpl(N)] static int Loop(double[] a,double y){ int n=0,i=0; do { if(a[i]<=y) n+=1; else n+=10; if(!(a[i]>=y)) n+=100; i++; } while(i<a.Length && !(a[i]>9)); return n; }
 [MethodImpl(N)] static int B(bool b)=>b?1:0;
 // small arguments with other bits in the upper half
 [MethodImpl(N)] static int Sb(sbyte v)=>v; [MethodImpl(N)] static int By(byte v)=>v; [MethodImpl(N)] static int Sh(short v)=>v; [MethodImpl(N)] static int Us(ushort v)=>v; [MethodImpl(N)] static int Ch(char v)=>v;
 [MethodImpl(N)] static int S1(int a,int b)=>Sb((sbyte)(a+b))+By((byte)(a+b))*3+Sh((short)(a*b))*5+Us((ushort)(a*b))*7+Ch((char)(a-b))*11;
 struct S { public sbyte a; public byte b; public short c; public ushort d; }
 [MethodImpl(N)] static int S2(int a,int b){ S s; s.a=(sbyte)(a+b); s.b=(byte)(a+b); s.c=(short)(a*b); s.d=(ushort)(a*b); return Sb(s.a)+By(s.b)*3+Sh(s.c)*5+Us(s.d)*7; }
 [MethodImpl(N)] static S Mk(int a)=>new S{a=(sbyte)a,b=(byte)a,c=(short)a,d=(ushort)a};
 [MethodImpl(N)] static int S3(int a){ S s=Mk(a); return Sb(s.a)+By(s.b)*3+Sh(s.c)*5+Us(s.d)*7; }
 [MethodImpl(N)] static int S4(int a,int b){ sbyte x=(sbyte)a; short y=(short)b; if(a==5) { x=(sbyte)(b+a); y=(short)(a-b); } return Sb(x)+Sh(y)*5+By((byte)x)*3+Us((ushort)y)*7; }
 static int Main(){ double n=double.NaN; float f=float.NaN;
  foreach(var (x,y,un) in new[]{(n,1.0,1),(1.0,n,1),(n,n,1)}){ Eq("lt",B(Lt(x,y)),0); Eq("le",B(Le(x,y)),0); Eq("gt",B(Gt(x,y)),0); Eq("ge",B(Ge(x,y)),0); Eq("nlt",B(Nlt(x,y)),1); Eq("nle",B(Nle(x,y)),1); Eq("ngt",B(Ngt(x,y)),1); Eq("nge",B(Nge(x,y)),1); Eq("eq",B(Eqq(x,y)),0); Eq("ne",B(Ne(x,y)),1); }
  foreach(var (x,y) in new[]{(f,1f),(1f,f),(f,f)}){ Eq("ltf",B(Ltf(x,y)),0); Eq("lef",B(Lef(x,y)),0); Eq("gtf",B(Gtf(x,y)),0); Eq("gef",B(Gef(x,y)),0); Eq("nltf",B(Nltf(x,y)),1); Eq("nlef",B(Nlef(x,y)),1); Eq("ngtf",B(Ngtf(x,y)),1); Eq("ngef",B(Ngef(x,y)),1); }

  Console.WriteLine($"S {S1(300,-7)} {S1(-300,1)} {S2(300,-7)} {S2(-300,1)} {S3(-300)} {S3(70000)} {S4(-300,70000)} {S4(5,-40000)} L {Loop(new[]{n,1,2,n,3},2)}");
  Console.WriteLine(bad==0?"ok":"BAD "+bad); return bad==0?100:101; }
}
