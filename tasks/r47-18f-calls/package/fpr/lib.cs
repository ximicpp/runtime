// fpr: compiled code keeps doubles, vectors and integers in callee-saved registers while interpreted code runs below it, throws, catches, filters and calls back
using System;using System.Runtime.CompilerServices;using System.Runtime.Intrinsics;using System.Numerics;
public interface ICB{double I(int[] s,int p);float V(int[] s,int p,Vector4 v);}
public class My:Exception{public My(string m):base(m){}}
public static class L{const MethodImplOptions NI=MethodImplOptions.NoInlining;public static int gcs;
[MethodImpl(NI)]static double D(int k)=>k*1.37+0.11;[MethodImpl(NI)]static long J(int k)=>k*0x123456789L+7;[MethodImpl(NI)]static object O(int k)=>k.ToString();
[MethodImpl(NI)]public static double Run(ICB cb,int[] s,int p){
 double a=D(p+1),b=D(p+2),c=D(p+3),d=D(p+4),e=D(p+5),f=D(p+6),g=D(p+7),h=D(p+8);double t=0;
 for(int i=0;i<2;i++){t+=B(cb,s,p,i);a+=b;b=b*0.5+c;c-=d;d+=e*0.25;e+=f;f-=g;g+=h;h=h*0.75+a;}
 return t+a*3+b*5+c*7+d*11+e*13+f*17+g*19+h*23;}
[MethodImpl(NI)]public static double RunF(ICB cb,int[] s,int p){
 float a=(float)D(p+1),b=(float)D(p+2),c=(float)D(p+3),d=(float)D(p+4),e=(float)D(p+5),f=(float)D(p+6),g=(float)D(p+7),h=(float)D(p+8),q=(float)D(p+9),r=(float)D(p+10);long x=J(p),y=J(p+1),z=J(p+2);object o1=O(p),o2=O(p+1);double t=0;
 for(int i=0;i<2;i++){t+=B(cb,s,p,i);a+=b;b=b*0.5f+c;c-=d;d+=e*0.25f;e+=f;f-=g;g+=h;h=h*0.75f+a;q+=r;r=r*0.5f+a;x+=y^z;y=y*3+x;z^=x;}
 return t+a*3+b*5+c*7+d*11+e*13+f*17+g*19+h*23+q+r+(x^y^z)%100003+o1.ToString().Length+((string)o2)[0];}
[MethodImpl(NI)]public static double RunV(ICB cb,int[] s,int p){
 var a=Vector128.Create(D(p+1),D(p+2));var b=Vector128.Create(D(p+3),D(p+4));var c=Vector128.Create(D(p+5),D(p+6));var v=new Vector4((float)D(p),2,3,4);var w=new Vector3(1,(float)D(p+1),3);double e=D(p+7),f=D(p+8);double t=0;
 for(int i=0;i<2;i++){t+=B(cb,s,p,i);a+=b;b=b*c;c-=a;v+=new Vector4(w,1);w*=1.5f;e+=f;f=f*0.5+e;t+=BV(cb,s,p,v);}
 return t+a[0]+a[1]*3+b[0]*5+b[1]*7+c[0]*11+c[1]*13+v.X+v.Y+v.Z+v.W+w.X+w.Y+w.Z+e+f;}
// no floating-point local lives across the calls of these, so they don't save d8-d15 themselves
[MethodImpl(NI)]static double B(ICB cb,int[] s,int p,int i){try{return cb.I(s,p+i*0);}catch(My m){return m.Message.Length;}catch(NullReferenceException){return 5;}}
[MethodImpl(NI)]static double BV(ICB cb,int[] s,int p,Vector4 v){try{return cb.V(s,p,v);}catch(My m) when(m.Message.Length>2){return 9;}catch(Exception e){return e.Message.Length>0?3:4;}}
// uses the registers itself, then throws
[MethodImpl(NI)]public static double C(int k,int n){double a=D(k),b=D(k+1),c=D(k+2),d=D(k+3),e=D(k+4),f=D(k+5),g=D(k+6),h=D(k+7);long x=J(k),y=J(k+1),z=J(k+2),u=J(k+3);
 for(int i=0;i<3;i++){Chk(k+i,n);a+=b;b+=c*0.5;c+=d;d-=e;e+=f;f*=1.5;g+=h;h-=a;x+=y;y^=z;z+=u;u*=3;}return a+b+c+d+e+f+g+h+(x^y^z^u)%1009;}
[MethodImpl(NI)]static void Chk(int k,int n){if(k==n)throw new My("chk"+k);if(k==n+100){object o=null;o.ToString();}}
[MethodImpl(NI)]public static double Fin(ICB cb,int[] s,int p){double a=D(p),b=D(p+1);double r=0;try{r=cb.I(s,p);}finally{r+=a*b;last=r;}return r+a-b;}public static double last;
}
