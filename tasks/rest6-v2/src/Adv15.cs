// Attacks on number 15: methods with EH that get into an exception filter through other methods that are inlined.
// Adv15 [rounds] [show]. 100 = right. The expected text is the text of the same calls without any inlining (class Slow has the same code, NoInlining).
using System; using System.Collections.Generic; using System.Linq; using System.Runtime.CompilerServices; using System.Threading;
interface IV { bool Go(int i); } sealed class V1 : IV { [MethodImpl(MethodImplOptions.AggressiveInlining)] public bool Go(int i) => P.Eh(i); } sealed class V2 : IV { [MethodImpl(MethodImplOptions.AggressiveInlining)] public bool Go(int i) => P.Fin(i); } class V3 : IV { public virtual bool Go(int i) => P.Eh2(i); }
struct SV : IV { public int K; [MethodImpl(MethodImplOptions.AggressiveInlining)] public bool Go(int i) { K++; return P.Eh(i + K); } }
abstract class A0 { public abstract bool Go(int i); } sealed class A1 : A0 { [MethodImpl(MethodImplOptions.AggressiveInlining)] public override bool Go(int i) => P.Fin(i); }
sealed class Res : IDisposable { public int I; public void Dispose() { P.Log("d" + I); } }
static class P
{
    const MethodImplOptions AI = MethodImplOptions.AggressiveInlining, NI = MethodImplOptions.NoInlining; [ThreadStatic] static string log; static readonly object gate = new object(); static readonly IV ro = new V1(); static readonly A0 ab = new A1();
    [MethodImpl(NI)] public static bool Log(string s) { log += s + " "; return true; }
    [MethodImpl(NI)] static void Throw(int i) { if (i % 3 != 2) throw new InvalidOperationException("t" + i); Log("no"); }
    [MethodImpl(NI)] static void Throw2(int i) { if (i % 2 == 0) throw new ArgumentException("a" + i); }
    // callees with EH
    [MethodImpl(AI)] public static bool Eh(int i) { try { Throw(i); } catch (InvalidOperationException e) when (Log("f" + e.Message)) { return Log("c" + i); } return i > 1; }
    [MethodImpl(AI)] public static bool Eh2(int i) { try { try { Throw(i); } finally { Log("fin" + i); } } catch (InvalidOperationException) { try { Throw2(i); } catch (ArgumentException e) { Log(e.Message); } } return true; }
    [MethodImpl(AI)] public static bool Fin(int i) { try { return Log("t" + i); } finally { Log("e" + i); } }
    [MethodImpl(AI)] static bool Lock(int i) { lock (gate) { return Log("l" + i); } }
    [MethodImpl(AI)] static bool Use(int i) { using var r = new Res { I = i }; return Log("u" + i); }
    [MethodImpl(AI)] static bool Each(IEnumerable<int> l) { int s = 0; foreach (int x in l) s += x; return Log("s" + s); }
    [MethodImpl(AI)] static bool Gen<T>(T x, int i) { try { return Log(typeof(T).Name + x); } finally { Log("g" + i); } }
    [MethodImpl(AI)] static bool EhLoop(int i) { for (int k = 0; k < 3; k++) { try { Throw(i + k); } catch (InvalidOperationException) { continue; } finally { Log("k" + k); } } return true; }
    // levels without EH
    [MethodImpl(AI)] static bool L1(int i) => Eh(i); [MethodImpl(AI)] static bool L2(int i) => L1(i); [MethodImpl(AI)] static bool L3(int i) => L2(i); [MethodImpl(AI)] static bool L4(int i) => L3(i) && Fin(i);
    [MethodImpl(AI)] static bool Multi(int i) { if (i % 2 == 0) { return L2(i) | Use(i); } int s = 0; while (s < 2) { s++; Lock(s); } return Gen("x", i) && Gen(i, i); }
    [MethodImpl(AI)] static bool Viface(IV v, int i) => v.Go(i); [MethodImpl(AI)] static bool Constrained<T>(T v, int i) where T : IV => v.Go(i) && v.Go(i + 1);
    [MethodImpl(AI)] static bool Dele(Func<int, bool> f, int i) => f(i); [MethodImpl(AI)] static bool RoCall(int i) => ro.Go(i) && ab.Go(i);
    // an inlinee that has a filter itself, and this filter calls a method with EH through another one
    [MethodImpl(AI)] static bool Inner(int i) { try { Throw(i); } catch (InvalidOperationException) when (L2(i) && Multi(i)) { return Log("inner"); } return Fin(i); }
    [MethodImpl(AI)] static bool InTry(int i) { try { Throw(i); return true; } catch (InvalidOperationException) { return L2(i) && EhLoop(i); } finally { L1(i + 1); } }

    [MethodImpl(NI)] static string F1(int i) { try { Throw(i); } catch (Exception) when (L1(i)) { Log("1"); } return "x"; }
    [MethodImpl(NI)] static string F2(int i) { try { Throw(i); } catch (Exception) when (L3(i) && L4(i)) { Log("2"); } return "x"; }
    [MethodImpl(NI)] static string F3(int i) { try { Throw(i); } catch (Exception) when (Multi(i) && EhLoop(i) && Each(new List<int> { i, 1 })) { Log("3"); } return "x"; }
    [MethodImpl(NI)] static string F4(int i, IV v) { try { Throw(i); } catch (Exception) when (Viface(v, i) && RoCall(i)) { Log("4"); } return "x"; }
    [MethodImpl(NI)] static string F5(int i) { try { Throw(i); } catch (Exception) when (Constrained(new SV(), i) && Dele(static x => Fin(x), i)) { Log("5"); } return "x"; }
    [MethodImpl(NI)] static string F6(int i) { try { Throw(i); } catch (Exception) when (Inner(i)) { Log("6"); } finally { Inner(i + 1); } return "x"; }
    [MethodImpl(NI)] static string F7(int i) { for (int k = 0; k < 2; k++) { try { try { Throw(i); } catch (Exception e) when (e.Message == "never" || (L2(i + k) && k > 5)) { Log("BAD"); } finally { InTry(i); } } catch (Exception) when (InTry2(i) && L1(k)) { Log("7"); if (k == 0) continue; L3(i); } } return "x"; }
    [MethodImpl(AI)] static bool InTry2(int i) => Enumerable.Range(0, i % 4).Select(static x => x + 1).Any(static x => x > 0) | Each(new HashSet<int> { i }) | L2(i);
    [MethodImpl(NI)] static string F8(int i, int a, long b, string s, double d) { int q = a * 3; long r = b + i; string t = s + i; try { Throw(i); q++; } catch (Exception) when (L4(q) && Multi((int)r) && t.Length > 0) { r += q; } return $"{q} {r} {t} {d + q}"; }  // locals live into and over the filter
    static async System.Threading.Tasks.Task<string> F9(int i) { string s = "q" + i; try { await System.Threading.Tasks.Task.Yield(); Throw(i); } catch (Exception) when (L2(i) && Lock(i)) { s += "h"; await System.Threading.Tasks.Task.Yield(); } return s; }
    static string One(int n, int i) { log = ""; string r; try { r = n switch { 1 => F1(i), 2 => F2(i), 3 => F3(i), 4 => F4(i, (i % 8) == 7 ? new V2() : i % 8 == 6 ? new V3() : new V1()), 5 => F5(i), 6 => F6(i), 7 => F7(i), _ => F8(i, 5, 7, "s", 1.5) }; } catch (Exception e) { r = e.GetType().Name; } return n + ":" + i + " " + r + " " + log; }
    static int Main(string[] a)
    {
        int rounds = a.Length > 0 ? int.Parse(a[0]) : 400, bad = 0; var want = new Dictionary<int, string>();  // the first calls run in tier 0, where nothing is inlined
        for (int r = 0; r < rounds; r++) { for (int n = 1; n <= 8; n++) for (int i = 0; i < 9; i++) { string g = One(n, i); if (want.TryAdd(n * 100 + i, g)) { if (a.Length > 1) Console.WriteLine(g); } else if (want[n * 100 + i] != g && bad++ < 10) Console.WriteLine($"WRONG round {r}\n  got  {g}\n  want {want[n * 100 + i]}"); } for (int i = 0; i < 3; i++) { string s = F9(i).Result; if (s != "q" + i + (i == 2 ? "" : "h")) { bad++; Console.WriteLine("WRONG async " + s); } } if (r % 50 == 0) Thread.Sleep(20); }
        uint h = 2166136261; foreach (var k in want.OrderBy(static x => x.Key)) foreach (char c in k.Value) h = (h ^ c) * 16777619; Console.WriteLine($"{want.Count} cases, {rounds} rounds, {bad} wrong, hash {h:x8}"); return bad == 0 ? 100 : 101;
    }
}
