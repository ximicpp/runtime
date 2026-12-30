using System; using System.Collections.Generic; using System.Linq; using HotA; using System.Runtime.CompilerServices;
class Prog { 
 [MethodImpl(MethodImplOptions.NoInlining)] static int InMain(int n){ int s=0; for(int i=0;i<n;i++) s+=Calls.Small(i)+HotB.Lib.Small(i); return s; }
 static int Main(){ long r=0; for(int k=0;k<3;k++){ int[] v={Calls.Loop(1000),Calls.UseList(50),Calls.UseDict(40),Calls.UseLinq(100),Calls.CallB(20),Calls.Skill(new Fire(),30),Calls.Throwing(3),Calls.Async(5).Result,Calls.Iter(10).Sum(),Calls.Fire(9),
   new Unit().Run(10),new HotB.Local().Run(10),HotB.Lib.Call(x=>x*2,10),HotB.Lib.Call(Calls.Small,10),InMain(100),new List<Unit>{new Unit(),new Unit()}.Sum(u=>u.Hp),HotB.Lib.Gen(new Unit()).Hp};
   if(k==0) Console.WriteLine(string.Join(" ",v)); foreach(int x in v) r=r*31+x; } Console.WriteLine(r); return 100; } }
