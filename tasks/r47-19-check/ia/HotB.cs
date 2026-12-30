using System; using System.Collections.Generic; using System.Runtime.CompilerServices;
namespace HotB {
public abstract class Base { public abstract int Update(int d); public virtual int Tick()=>5; public int Run(int n){ int s=0; for(int i=0;i<n;i++) s+=Update(1)+Tick(); return s; } }
public class Local : Base { public override int Update(int d)=>d*2; }
public static class Lib {
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Work(int n){ int s=1; for(int i=0;i<n;i++) s=s*31+Small(i); return s; }
  public static int Small(int x)=>x^5;
  [MethodImpl(MethodImplOptions.NoInlining)] public static T Gen<T>(T x){ var l=new List<T>{x,x}; return l[l.Count-1]; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Call(Func<int,int> f,int n){ int s=0; for(int i=0;i<n;i++) s+=f(i); return s; }
}}
