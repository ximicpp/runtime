using System; using System.Diagnostics; using System.Runtime.CompilerServices; using System.Threading; using System.Linq;
class P {
  [MethodImpl(MethodImplOptions.NoInlining)] static int A(){ return new StackFrame(0,false).GetILOffset(); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int B(int x){ x*=3; Volatile.Write(ref s,x); return new StackFrame(0,false).GetILOffset(); }
  [MethodImpl(MethodImplOptions.NoInlining)] static int C(int x){ x*=3; Volatile.Write(ref s,x); x+=s; Volatile.Write(ref s,x); x^=s; return new StackFrame(0,false).GetILOffset(); }
  [MethodImpl(MethodImplOptions.NoInlining)] static void T(int x){ Volatile.Write(ref s,x); throw new InvalidOperationException(); }
  static int D(){ try{T(1);}catch(Exception e){return new StackTrace(e,false).GetFrame(0).GetILOffset();} return -1; }
  static int s; static long bad,n;
  static void Main(string[] a){
    int ms=a.Length>0?int.Parse(a[0]):5000; int[] want={A(),B(1),C(1),D()}; Console.WriteLine(string.Join(",",want));
    if(want.Distinct().Count()!=4) Console.WriteLine("offsets not distinct");
    var sw=Stopwatch.StartNew(); var ts=Enumerable.Range(0,8).Select(t=>new Thread(()=>{long c=0,b=0; int i=t; while(sw.ElapsedMilliseconds<ms){ int k=i++&3; int r=k==0?A():k==1?B(i):k==2?C(i):D(); if(r!=want[k])b++; c++; } Interlocked.Add(ref bad,b); Interlocked.Add(ref n,c);})).ToArray();
    foreach(var t in ts)t.Start(); foreach(var t in ts)t.Join(); Console.WriteLine($"checks {n} wrong {bad}");
    for(int r=0;r<5;r++){ sw.Restart(); for(int i=0;i<200000;i++)A(); Console.Write($"{sw.Elapsed.TotalNanoseconds/200000:F0} "); } Console.WriteLine("ns per StackFrame"); Environment.Exit(bad==0?100:1);
  } }
