using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

// Every kind of call whose target can't be prepared: extern methods without a body
class V { [MethodImpl(MethodImplOptions.NoInlining)] public virtual extern void M(); public extern void I(); public extern V(); public V(int x) { } }
interface IV { void M(); }
class VI : IV { public extern void M(); }
struct S { public extern void M(); public extern override string ToString(); }
static class G<T> { public static extern void M(); }

static unsafe class P
{
    const MethodImplOptions No = MethodImplOptions.NoInlining;
    static string t;
    [MethodImpl(No)] static void Nothing() { }
    [MethodImpl(No)] static void Log(string s) => t += s;
    static extern void NoBody();
    static extern int NoBodyInt(int a, long b, string c);
    static extern void NoBodyG<T>(T x);
    static extern int Prop { get; }

    [MethodImpl(No)] static void A1() { try { NoBody(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A2() { try { NoBodyInt(1, 2, "3"); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A3() { try { int x = NoBodyInt(1, 2, "3"); try { Log(x.ToString()); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A4<T>(T x) { try { NoBodyG(x); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A5<T>() { try { G<T>.M(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A6(V v) { try { v.M(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A7(IV v) { try { v.M(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A8(V v) { try { v.I(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void A9() { try { new V(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void B1(delegate*<void> f) { try { f(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void B2(Action a) { try { a(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void B3(Action<V> a, V v) { try { a(v); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void B4() { try { int x = Prop; try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); GC.KeepAlive(x); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void B5(S s) { try { s.M(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    // The handler of a try that ended before the call
    [MethodImpl(No)] static void E1() { try { try { Nothing(); } catch (Exception) { Log("wrong "); } NoBody(); Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name); } }
    // The last thing in the try
    [MethodImpl(No)] static void E2() { try { try { NoBody(); } catch (Exception e) { Log("right " + e.GetType().Name); } } catch (Exception) { Log(" wrong"); } }
    // In a filter, a catch and a finally
    [MethodImpl(No)] static bool Bad() { NoBody(); return true; }
    [MethodImpl(No)] static void E3() { try { try { throw new Exception(); } catch (Exception) when (Bad()) { Log("wrong "); } } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void E4() { try { try { throw new Exception(); } catch (Exception) { NoBody(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } } catch (Exception e) { Log("right " + e.GetType().Name); } }
    [MethodImpl(No)] static void E5() { try { try { Nothing(); } finally { NoBody(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } } catch (Exception e) { Log("right " + e.GetType().Name); } }
    // An exception, then a null dereference and a second failing call in the same method
    [MethodImpl(No)] static void E6(string s)
    {
        for (int i = 0; i < 2; i++)
        {
            try { NoBody(); try { Nothing(); } catch (Exception) { Log("wrong "); } Log("after "); } catch (Exception e) { Log("right " + e.GetType().Name + " "); }
            try { Nothing(); try { Log(s.Length.ToString()); } catch (NullReferenceException) { Log("right2 "); } } catch (Exception) { Log("wrong2 "); }
        }
    }
    // The null dereference is the first instruction of a try
    [MethodImpl(No)] static int E7(int[] a) { try { return a[0]; } catch (NullReferenceException) { Log("right"); return 0; } }
    static void Run(string n, Action a) { t = ""; try { a(); } catch (Exception e) { t += "ESCAPED " + e.GetType().Name; } Console.WriteLine($"{n,-24} {t}"); }
    static void Main()
    {
        var v = new V(1);
        for (int i = 0; i < 2; i++)
        {
            Run("static", A1); Run("static, result", A2); Run("static, result used", A3); Run("generic method", () => A4("x")); Run("generic method, int", () => A4(1));
            Run("generic type", A5<string>); Run("virtual", () => A6(v)); Run("interface", () => A7(new VI())); Run("instance", () => A8(v)); Run("constructor", A9);
            Run("calli", () => B1(&NoBody)); Run("static delegate", () => B2(NoBody)); Run("instance delegate", () => B2(v.I)); Run("virtual delegate", () => B2(v.M));
            Run("open instance delegate", () => B3((Action<V>)Delegate.CreateDelegate(typeof(Action<V>), typeof(V).GetMethod("I")), v));
            Run("open virtual delegate", () => B3((Action<V>)Delegate.CreateDelegate(typeof(Action<V>), typeof(V).GetMethod("M")), v));
            Run("property", B4); Run("struct", () => B5(default));
            Run("after a try", E1); Run("end of a try", E2); Run("in a filter", E3); Run("in a catch", E4); Run("in a finally", E5); Run("twice", () => E6(null)); Run("null array", () => E7(null));
        }
    }
}
