using System;
using System.Reflection.Emit;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

// The failing call is the last one in a try with a finally (also lock and using)
class V { [MethodImpl(MethodImplOptions.NoInlining)] public virtual extern void M(); public extern void I(); public extern V(); public V(int x) { } public virtual void Ok() { } }
interface IV { void M(); }
class VI : IV { public extern void M(); }
static class G<T> { public static extern void M(); }
struct D : IDisposable { public void Dispose() => P.Log("disposed "); }

static unsafe class P
{
    const MethodImplOptions No = MethodImplOptions.NoInlining;
    static string t; static readonly object o = new();
    [MethodImpl(No)] public static void Log(string s) => t += s;
    static extern void NoBody();
    static extern int NoBodyInt(int a, long b, string c);
    static extern void NoBodyG<T>(T x);
    [DllImport("lib")] static extern void Marshal([MarshalAs(UnmanagedType.LPStr)] int s);
    [DllImport("nolib")] static extern void NoLib();
    [DllImport("nolib")] static extern void NoLibString(string s);
    [MethodImpl(No)] static void Throws() => throw new InvalidOperationException();
    [MethodImpl(No)] static void A0() { try { Throws(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A1() { try { NoBody(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A2() { try { NoBodyInt(1, 2, "3"); } finally { Log("finally "); } }
    [MethodImpl(No)] static int A3() { try { return NoBodyInt(1, 2, "3"); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A4<T>(T x) { try { NoBodyG(x); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A5<T>() { try { G<T>.M(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A6(V v) { try { v.M(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A7(IV v) { try { v.M(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A8(V v) { try { v.I(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void A9() { try { new V(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void B1(delegate*<void> f) { try { f(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void B2(Action a) { try { a(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void B3(Action<V> a, V v) { try { a(v); } finally { Log("finally "); } }
    [MethodImpl(No)] static void B4() { try { Marshal(1); } finally { Log("finally "); } }
    [MethodImpl(No)] static void B5() { try { NoLib(); } finally { Log("finally "); } }
    [MethodImpl(No)] static void B6() { try { NoLibString("a"); } finally { Log("finally "); } }
    [MethodImpl(No)] static void C1() { lock (o) { Marshal(1); } }
    [MethodImpl(No)] static void C2() { using (new D()) { Marshal(1); } }
    [MethodImpl(No)] static void C3() { try { try { Marshal(1); } catch (MarshalDirectiveException) when (t == "") { Log("caught "); throw; } } finally { Log("finally "); } }
    [MethodImpl(No)] static void C4() { try { try { Marshal(1); } finally { Log("one "); } } finally { Log("two "); } }
    [MethodImpl(No)] static void C5() { foreach (var x in new[] { 1 }) { try { Marshal(x); } catch (MarshalDirectiveException) { Log("caught "); } finally { Log("finally "); } } }
    static void Run(string n, Action a) { t = ""; try { a(); Log("no exception"); } catch (Exception e) { Log(e.GetType().Name); } if (Monitor.IsEntered(o)) { Log(" LOCK HELD"); Monitor.Exit(o); } Console.WriteLine($"{n,-24} {t}"); }
    static void Main()
    {
        var v = new V(1); var dm = new DynamicMethod("bad", null, null, typeof(P).Module); var il = dm.GetILGenerator(); il.Emit(OpCodes.Add); il.Emit(OpCodes.Ret); var dma = (Action)dm.CreateDelegate(typeof(Action));
        Action<V> Open(string s) => (Action<V>)Delegate.CreateDelegate(typeof(Action<V>), typeof(V).GetMethod(s));
        for (int i = 0; i < 2; i++)
        {
            Run("throwing method", A0); Run("static", A1); Run("static, result", A2); Run("static, returned", () => A3()); Run("generic method", () => A4("x")); Run("generic type", A5<string>);
            Run("virtual", () => A6(v)); Run("interface", () => A7(new VI())); Run("instance", () => A8(v)); Run("constructor", A9); Run("calli", () => B1(&NoBody));
            Run("static delegate", () => B2(NoBody)); Run("instance delegate", () => B2(v.I)); Run("dynamic method", () => B2(dma)); Run("null delegate", () => B2(null));
            Run("open virtual delegate", () => B3(Open("M"), v)); Run("open virtual, null", () => B3(Open("Ok"), null)); Run("bad marshalling", B4); Run("missing library", B5); Run("missing library, string", B6);
            Run("lock", C1); Run("using", C2); Run("filter and rethrow", C3); Run("two finally", C4); Run("catch and finally", C5);
        }
    }
}
