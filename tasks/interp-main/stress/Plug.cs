// plug.dll: loaded into collectible load contexts again and again. Run(round) gives a number that only depends on round.
using System; using System.Collections.Generic; using System.Linq; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading.Tasks;
public interface IShape { long Area(long k); long Twice(long k) => Area(k) * 2; }
public class Sq : IShape { public long a; public string s; public long Area(long k) => a * a + k + s.Length; }
public struct Ci : IShape { public double r; public long id; public long Area(long k) => (long)(r * r * 3) + id - k; public long Twice(long k) => Area(k) + 1; }
public struct Big { public long a, b, c, d; public string s; public double e; public static Big Make(long k) => new Big { a = k, b = k * 3, c = ~k, d = k ^ 77, s = "b" + (k & 7), e = k * 0.5 }; public long Sum() => a + b + c + d + s.Length + (long)e; }
public class Node<T> { public T v; public Node<T> next; public static int count; public static readonly List<T> all = new List<T>(); static Node() { count = 5; } public Node(T x, Node<T> n) { v = x; next = n; count++; } }
public abstract class Op { public abstract long Do(long x); public virtual T Pass<T>(T x) => x; }
public class Add : Op { readonly long k; public Add(long x) { k = x; } public override long Do(long x) => x + k; public override T Pass<T>(T x) { if (x is string) return (T)(object)(x + "!"); return x; } }
public class Mul : Op { readonly long k; public Mul(long x) { k = x; } public override long Do(long x) => x * k ^ (x >> 7); }
public class PlugEx : Exception { public long v; public PlugEx(long x) : base("plug " + x) { v = x; } }
public static unsafe class Plug {
  [ThreadStatic] static long ts; static long st = 3; static readonly Dictionary<Type, Func<long, long>> map = new Dictionary<Type, Func<long, long>>();
  static long Gen<T>(T[] a, Func<T, long> f) { long s = 0; foreach (T t in a) s = s * 31 + f(t); return s; }
  static long Iface<T>(T t, long k) where T : IShape => t.Area(k) + t.Twice(k + 1);
  static long Rec(long n, Big b) { if (n == 0) return b.Sum(); var c = b; c.a += n; return Rec(n - 1, c) + (n & 3); }
  static long Ex(long k) { long r = 0; try { try { if ((k & 1) == 0) throw new PlugEx(k); r = 1; } finally { r += 10; } } catch (PlugEx e) when (e.v == k) { r += e.v; } catch (Exception) { r = -1; } return r; }
  static async Task<long> As(long k) { long s = 0; for (int i = 0; i < 3; i++) { await Task.Yield(); s += await In(k + i); } try { await Bad(k); } catch (PlugEx e) { s += e.v; } return s; }
  static async Task<long> In(long k) { await Task.CompletedTask; return k * 7; }
  static async Task Bad(long k) { await Task.Yield(); throw new PlugEx(k & 1023); }
  [UnmanagedCallersOnly] static long Rev(int a, double b, long c) => a + (long)b + c;
  delegate long DN(int a, float b); static long FromNative(int a, float b) => a * 2 + (long)b;
  static IEnumerable<long> It(long n) { for (long i = 0; i < n; i++) yield return i * i; }
  static ref long Slot(long[] a, int i) => ref a[i];
  [MethodImpl(MethodImplOptions.NoInlining)] public static long Run(long round) {
    long s = 17; ts = round; st += 0;
    IShape[] sh = { new Sq { a = round & 255, s = "sq" }, new Ci { r = 2.5, id = round & 63 }, new Sq { a = 3, s = "x" + (round & 15) } };
    for (int i = 0; i < 200; i++) { var x = sh[i % 3]; s = s * 3 + x.Area(i) + x.Twice(i); }
    s += Iface(new Ci { r = 1.5, id = 4 }, round & 7) + Iface(new Sq { a = 4, s = "q" }, 2);
    Node<Big> n = null; Node<string> m = null; for (int i = 0; i < 20; i++) { n = new Node<Big>(Big.Make(round + i), n); m = new Node<string>("n" + i, m); }
    for (var p = n; p != null; p = p.next) s = s * 5 + p.v.Sum(); for (var p = m; p != null; p = p.next) s += p.v.Length; s += m.v.Length;
    s += Gen(new[] { 1, 2, 3 }, v => v + (round & 3)) + Gen(new[] { "a", "bb" }, v => v.Length) + Gen(new[] { Big.Make(1), Big.Make(round) }, v => v.Sum());
    Op[] ops = { new Add(round & 31), new Mul(3), new Add(9) }; for (int i = 0; i < 100; i++) s = ops[i % 3].Do(s); s += ops[0].Pass("abc").Length + ops[1].Pass(7) + ops[2].Pass(Big.Make(3)).Sum();
    s += Rec(30, Big.Make(round)); for (int i = 0; i < 4; i++) s += Ex(round + i);
    s += As(round & 4095).GetAwaiter().GetResult();
    delegate* unmanaged<int, double, long, long> f = &Rev; s += f(3, 4.5, round);
    DN d = FromNative; var fp = (delegate* unmanaged<int, float, long>)Marshal.GetFunctionPointerForDelegate(d); s += fp(5, 6.5f); GC.KeepAlive(d);
    var g = new Dictionary<string, Big>(); for (int i = 0; i < 30; i++) g["k" + i] = Big.Make(i + round); foreach (var kv in g) s = s * 7 + kv.Key.Length + kv.Value.Sum();
    s += It(20).Where(v => (v & 1) == 0).Select(v => new Ci { r = v, id = v }).Sum(c => c.Area(1));
    lock (map) { map[typeof(Big)] = v => v + 1; map[typeof(Node<Ci>)] = v => v * 2; s += map[typeof(Big)](s & 15) + map[typeof(Node<Ci>)](4); }
    var arr = new long[10]; for (int i = 0; i < 10; i++) Slot(arr, i) = s + i; Array.Sort(arr, (a, b) => b.CompareTo(a)); s ^= arr[3];
    s += Task.Run(() => Rec(10, Big.Make(round))).Result; object bx = new Ci { r = 1, id = round & 7 }; s += ((IShape)bx).Twice(2);
    return s + ts + st;
  }
}
