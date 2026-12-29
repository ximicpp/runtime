using System;using System.Runtime.CompilerServices;using System.Runtime.Intrinsics;using System.Numerics;using System.Threading;
class P:ICB{const MethodImplOptions NI=MethodImplOptions.NoInlining;static object nul;
public double I(int[] s,int p){if(p>=s.Length)return 1.5;int k=s[p];double q=p*2.5+k,q2=q*3;switch(k){
case 0:return L.Run(this,s,p+1)+q;
case 1:throw new My("one"+p);
case 2:return L.C(p,p+1)+q;
case 3:try{return L.C(p,p+2)+q2;}catch(My m){return L.Run(this,s,p+1)+m.Message.Length+q;}
case 4:try{return L.Run(this,s,p+1)+L.C(p,p);}catch(My m){q=q*2+m.Message.Length;throw;}
case 5:try{return nul.ToString().Length;}catch(NullReferenceException){return L.RunF(this,s,p+1)-q;}
case 6:GC.Collect(p&1);L.gcs++;return L.RunV(this,s,p+1)*0.5;
case 7:try{return L.RunF(this,s,p+1);}finally{q2+=L.last;last=q2;}
case 8:return nul.GetHashCode();
case 9:var v=new Vector4((float)q);for(int i=0;i<4;i++){v=v*v-new Vector4(0.5f);v=Vector4.Min(v,new Vector4(100));}return v.X+v.W+(double)L.RunV(this,s,p+1);
case 10:try{return I2(s,p+1)+L.C(p,p+101);}catch(Exception e) when(F(e,p)){return q+e.GetType().Name.Length;}
default:return I2(s,p+1)*1.25+L.Fin(this,s,p+1);}}
static double last;
[MethodImpl(NI)]static bool F(Exception e,int p){last+=L.C(p,999);return (p&1)==0||e is NullReferenceException;}
[MethodImpl(NI)]double I2(int[] s,int p){double a=p,b=p*0.5;double r=I(s,p);return a+b*r;}
public float V(int[] s,int p,Vector4 v){if(p<s.Length&&s[p]==1)throw new My(p%2==0?"abcd":"a");if(p<s.Length&&s[p]==8)return nul.ToString().Length;v=v*2;return v.X+v.W;}
static string T(P x,int[] s,int k){try{double r=k==0?L.Run(x,s,0):k==1?L.RunF(x,s,0):L.RunV(x,s,0);return BitConverter.DoubleToInt64Bits(r).ToString("x");}catch(Exception e){return e.GetType().Name+e.Message.Length;}}
static ulong H(ulong h,string t){foreach(char c in t)h=(h^c)*1099511628211;return h;}
static void All(int from,int to,ulong[] res){var x=new P();for(int a=from;a<to;a++)for(int k=0;k<3;k++){ulong h=0;for(int b=0;b<12;b++)for(int c=0;c<12;c++){string t=T(x,new[]{a,b,c},k);h=H(h,t);}res[a*3+k]=h;}}
static int Main(string[] a){int n=a.Length>0?int.Parse(a[0]):3;for(int r=0;r<n;r++){var res=new ulong[36];last=0;if(r==n-1&&a.Length>1){var t=new Thread[3];for(int i=0;i<3;i++){int j=i;t[i]=new Thread(()=>All(j*4,j*4+4,res));t[i].Start();}foreach(var q in t)q.Join();}else All(0,12,res);for(int i=0;i<36;i++)Console.WriteLine(r+" "+i/3+" "+i%3+" "+res[i].ToString("x"));}Console.Error.WriteLine("GCs "+L.gcs);return 100;}}
