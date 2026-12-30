using System; using System.Runtime.CompilerServices;
class P { static int n; static object O(int k)=>new string('a',k+3);
 static void Thr(object a){ GC.Collect(); GC.WaitForPendingFinalizers(); object[] x=new object[100]; for(int i=0;i<100;i++) x[i]=new byte[40]; GC.Collect(); n+=x.Length; throw new Exception(""+a); }
 [MethodImpl(MethodImplOptions.NoInlining)] static object Mk(int k)=>new Q{v=k};
 [MethodImpl(MethodImplOptions.NoInlining)] static void A(int k){ if(k<0) return; Thr(Mk(k)); }
 [MethodImpl(MethodImplOptions.NoInlining)] static void B(int k){ try { A(k); } catch(Exception e){ if(e.Message=="") return; Thr(Mk(k+100)); } }
 static void Main(){ System.Environment.ExitCode=100; for(int i=0;i<3;i++){ try { A(i); } catch(Exception e){ Console.WriteLine(e.Message); } try { B(i); } catch(Exception e){ Console.WriteLine(e.Message); } } } }
class Q { public int v; public override string ToString()=>"q"+v; }
