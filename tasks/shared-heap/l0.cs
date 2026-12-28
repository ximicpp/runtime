using System; using System.Runtime.CompilerServices; public struct Big{public long A,B,C,D;} public unsafe class Plug {
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F0(int a)=>a+0;
 [MethodImpl(MethodImplOptions.NoInlining)] public static Big G0(object o,int a)=>new Big{A=a+0,D=o==null?1:2};
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F1(int a)=>a+1;
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F2(int a)=>a+2;
 [MethodImpl(MethodImplOptions.NoInlining)] public static Big G2(object o,int a)=>new Big{A=a+2,D=o==null?1:2};
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F3(int a)=>a+3;
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F4(int a)=>a+4;
 [MethodImpl(MethodImplOptions.NoInlining)] public static Big G4(object o,int a)=>new Big{A=a+4,D=o==null?1:2};
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F5(int a)=>a+5;
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F6(int a)=>a+6;
 [MethodImpl(MethodImplOptions.NoInlining)] public static Big G6(object o,int a)=>new Big{A=a+6,D=o==null?1:2};
 [MethodImpl(MethodImplOptions.NoInlining)] public static int F7(int a)=>a+7;
 public static int N()=>8;
 public static void P(IntPtr[] p){p[0]=(IntPtr)(delegate*<int,int>)&F0;p[1]=(IntPtr)(delegate*<int,int>)&F1;p[2]=(IntPtr)(delegate*<int,int>)&F2;p[3]=(IntPtr)(delegate*<int,int>)&F3;p[4]=(IntPtr)(delegate*<int,int>)&F4;p[5]=(IntPtr)(delegate*<int,int>)&F5;p[6]=(IntPtr)(delegate*<int,int>)&F6;p[7]=(IntPtr)(delegate*<int,int>)&F7;}
 public static int Direct(int a){int s=0;s^=F0(a);s^=F3(a);s^=F6(a);return s;}
}