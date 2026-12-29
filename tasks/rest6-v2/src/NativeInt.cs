using System;using System.Runtime.CompilerServices;
struct Data{public int A,B;} struct R{public object O;public int A;}
class P{
 [MethodImpl(MethodImplOptions.NoInlining)] static T Read<T>(T[] a,nint i)=>a[i];
 [MethodImpl(MethodImplOptions.NoInlining)] static void Write<T>(T[] a,nint i,T v)=>a[i]=v;
 [MethodImpl(MethodImplOptions.NoInlining)] static T[] Create<T>(nint n)=>new T[n];
 static void T(string n,Action a){string r;try{a();r="no exception";}catch(Exception e){r=e.GetType().Name;}Console.Write(n+": "+r+"; ");}
 static void Main(){nint x=unchecked((nint)0x100000001);T("read",()=>Read(new Data[2],x));T("read ref",()=>Read(new R[2],x));T("write",()=>Write(new Data[2],x,default));T("write ref",()=>Write(new R[2],x,default));T("int[]",()=>Create<int>(x));T("object[]",()=>Create<object>(x));T("neg",()=>Create<int>(-1));T("read -1",()=>Read(new Data[2],-1));T("ok",()=>{var a=Create<Data>(3);Write(a,(nint)2,new Data{A=5});if(Read(a,(nint)2).A!=5||a.Length!=3)throw new Exception();});Console.WriteLine();}
}
