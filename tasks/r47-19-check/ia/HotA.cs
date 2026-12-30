using System; using System.Collections.Generic; using System.Linq; using System.Runtime.CompilerServices; using System.Threading.Tasks;
namespace HotA {
public struct Item { public int Id; public float V; public string Name; public override int GetHashCode()=>Id; public override bool Equals(object o)=>o is Item i && i.Id==Id; }
public class Unit : HotB.Base { public int Hp=100; public override int Update(int d){ Hp-=d; return Hp; } public virtual int Extra(int x)=>x*3; }
public interface ISkill { int Cast(int x); }
public class Fire : ISkill { public int Cast(int x)=>x+7; }
public static class Calls {
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Loop(int n){ int s=0; for(int i=0;i<n;i++) s+=i*3^s; return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int UseList(int n){ var l=new List<Item>(); for(int i=0;i<n;i++) l.Add(new Item{Id=n-i,Name="x"+i}); l.Sort((a,b)=>a.Id-b.Id); int s=0; foreach(var x in l) s=s*7+x.Id; return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int UseDict(int n){ var d=new Dictionary<Item,Unit>(); for(int i=0;i<n;i++) d[new Item{Id=i%13}]=new Unit(); int s=0; foreach(var k in d) s+=k.Key.Id+k.Value.Update(3); return s; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int UseLinq(int n)=>Enumerable.Range(0,n).Where(x=>x%3==0).Select(x=>new Item{Id=x}).Sum(x=>x.Id);
  [MethodImpl(MethodImplOptions.NoInlining)] public static int CallB(int n)=>HotB.Lib.Work(n)+HotB.Lib.Gen<Item>(new Item{Id=n}).Id+HotB.Lib.Gen<int>(n)+HotB.Lib.Gen<string>("a").Length;
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Skill(ISkill s,int n){ int r=0; for(int i=0;i<n;i++) r+=s.Cast(i); return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] public static int Throwing(int n){ try { if(n>0) throw new InvalidOperationException("a"+n); return 0; } catch(InvalidOperationException e){ return e.Message.Length; } finally { s_f++; } }
  static int s_f;
  public static async Task<int> Async(int n){ int s=0; for(int i=0;i<n;i++){ await Task.Yield(); s+=i; } return s; }
  public static IEnumerable<int> Iter(int n){ for(int i=0;i<n;i++) yield return i*i; }
  public static int Small(int x)=>x+1;
  public static event Action<int> Ev; public static int Fire(int n){ int r=0; Ev+=x=>r+=x; Ev(n); return r; }
}}
