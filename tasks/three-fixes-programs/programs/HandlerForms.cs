// For dotnet/runtime#139854: 24 forms of a handler that throws while a later handler of the same try contains a try. The output must be the same as with compiled code.
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Threading.Tasks;
class E1:Exception{} class E2:E1{} class E3:Exception{}
class D:IDisposable{ public void Dispose(){ P.L("dispose"); } }
struct SE{ public SE GetEnumerator()=>this; int i; public int Current=>i; public bool MoveNext()=>++i<3; public void Dispose()=>P.L("sd"); }
static class P{
 static System.Text.StringBuilder sb=new(); public static void L(string s)=>sb.Append(s).Append(' ');
 [MethodImpl(MethodImplOptions.NoInlining)] static void T<X>() where X:Exception,new(){ throw new X(); }
 [MethodImpl(MethodImplOptions.NoInlining)] static bool F(bool b,string s){ L("f"+s); return b; }
 [MethodImpl(MethodImplOptions.NoInlining)] static void N(){ L("n"); }
 static void NestedTryCatch(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(E1){ L("b"); }catch(Exception){ L("c"); try{ N(); }catch(E3){ L("d"); } } }
 static void NestedFinally(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }
 static void NestedInFirst(){ try{ T<E2>(); }catch(E2){ try{ T<E3>(); }catch(E3){ L("i"); T<E3>(); } }catch(Exception){ L("c"); } }
 static void NestedInMiddle(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(E1){ try{ N(); }finally{ N(); } }catch(Exception){ L("c"); } }
 static void NestedInMiddle2(){ try{ T<E1>(); }catch(E2){ L("a"); T<E3>(); }catch(E1){ L("m"); try{ T<E3>(); }finally{ N(); } }catch(Exception){ L("c"); try{ N(); }finally{ N(); } } }
 static void Rethrow(){ try{ T<E2>(); }catch(E2){ L("a"); throw; }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }
 static void Foreach(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); foreach(var x in (IEnumerable<int>)new[]{1,2}) L("x"+x); } }
 static void ForeachStruct(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); foreach(var x in new List<int>{1,2}) L("x"+x); } }
 static object o=new(); static void Lock(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); lock(o) N(); } }
 static void Using(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); using(new D()) N(); } }
 static void Filter(){ try{ T<E2>(); }catch(E2) when(F(true,"1")){ L("a"); T<E3>(); }catch(Exception) when(F(true,"2")){ L("c"); try{ N(); }catch when(F(true,"3")){ } } }
 static void FilterNo(){ try{ T<E2>(); }catch(E2) when(F(false,"1")){ L("a"); try{ N(); }catch{ } }catch(E1) when(F(true,"2")){ L("b"); T<E3>(); }catch(Exception) when(F(true,"3")){ L("c"); try{ N(); }catch{ } } }
 static void WithFinally(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } }finally{ L("fin"); } }
 static void TwoLevels(){ try{ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }catch(E3){ L("o"); T<E1>(); }catch(Exception){ L("p"); try{ N(); }catch{ } } }
 static void InCatch(){ try{ T<E1>(); }catch(E1){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ try{ N(); }finally{ N(); } }catch{ } } }catch(Exception){ L("q"); try{ N(); }finally{ N(); } } }
 static void InFinally(){ try{ N(); }finally{ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } } }
 static void Hw(){ string s=null; try{ L(s.Length+""); }catch(NullReferenceException){ L("a"); L((new int[1])[s==null?1:0]+""); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }
 [MethodImpl(MethodImplOptions.Synchronized)] static void Sync(){ try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }
 static async Task Async(){ await Task.Yield(); try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }
 static async Task Async2(){ try{ await Task.Yield(); T<E2>(); }catch(E2){ L("a"); await Task.Yield(); T<E3>(); }catch(Exception){ L("c"); try{ await Task.Yield(); }finally{ await Task.Yield(); L("d"); } } }
 static IEnumerable<int> It(){ try{ yield return 1; try{ T<E2>(); }catch(E2){ L("a"); T<E3>(); }catch(Exception){ L("c"); try{ N(); }finally{ L("d"); } } }finally{ L("it"); } }
 static void Iter(){ foreach(var x in It()) L("y"+x); }
 class G<X> where X:Exception,new(){ public void M<Y>() where Y:Exception,new(){ try{ T<X>(); }catch(X){ L(typeof(Y).Name); T<Y>(); }catch(Exception){ L("c"+typeof(X).Name); try{ N(); }finally{ L("d"); } } } }
 static void Many(){ try{ T<E2>(); }catch(DivideByZeroException){ try{ N(); }finally{ N(); } }catch(E2){ L("a"); T<E3>(); }catch(E1){ try{ N(); }finally{ N(); } }catch(E3){ L("w3"); try{ N(); }catch{ try{ N(); }finally{ N(); } } }catch(Exception){ L("c"); try{ N(); }finally{ N(); } } }
 static void Loop(){ for(int i=0;i<2;i++){ try{ try{ T<E2>(); }catch(E2){ L("a"); if(i==0) continue; T<E3>(); }catch(Exception){ L("c"); try{ if(i==0) break; }finally{ L("d"); } } }catch(E3){ L("o"); } } }
 static void Run(string n,Action a){ sb.Clear(); string r; try{ a(); r="returns"; }catch(Exception e){ r=e.GetType().Name; } Console.WriteLine(n+": "+sb+"-> "+r); }
 static int Main(){
  Run("NestedTryCatch",NestedTryCatch); Run("NestedFinally",NestedFinally); Run("NestedInFirst",NestedInFirst); Run("NestedInMiddle",NestedInMiddle); Run("NestedInMiddle2",NestedInMiddle2); Run("Rethrow",Rethrow); Run("Foreach",Foreach); Run("ForeachStruct",ForeachStruct); Run("Lock",Lock); Run("Using",Using); Run("Filter",Filter); Run("FilterNo",FilterNo); Run("WithFinally",WithFinally); Run("TwoLevels",TwoLevels); Run("InCatch",InCatch); Run("InFinally",InFinally); Run("Hw",Hw); Run("Sync",Sync); Run("Async",()=>Async().GetAwaiter().GetResult()); Run("Async2",()=>Async2().GetAwaiter().GetResult()); Run("Iter",Iter); Run("Generic",()=>new G<E2>().M<E3>()); Run("Many",Many); Run("Loop",Loop); return 100; } }
