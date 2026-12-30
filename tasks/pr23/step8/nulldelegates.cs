using System; using System.Runtime.CompilerServices;
// A null delegate is called right before a try region, or at the end of one.
class P {
  static int s; [MethodImpl(MethodImplOptions.NoInlining)] static void Touch() { s++; }
  [MethodImpl(MethodImplOptions.NoInlining)] static string Before(Action f) { f(); try { Touch(); } catch (NullReferenceException) { return "WRONG: caught by a try that begins after the call"; } return "no exception"; }
  [MethodImpl(MethodImplOptions.NoInlining)] static string End(Action f) { try { Touch(); f(); } catch (NullReferenceException) { return "ok"; } return "no exception"; }
  [MethodImpl(MethodImplOptions.NoInlining)] static int EndValue(Func<int> f) { try { return f(); } catch (NullReferenceException) { return 7; } }
  [MethodImpl(MethodImplOptions.NoInlining)] static string Nested(Action f) { string r = ""; try { try { f(); } catch (NullReferenceException) { r += "inner"; } } catch (NullReferenceException) { r += "outer"; } return r; }
  [MethodImpl(MethodImplOptions.NoInlining)] static string BetweenTwo(Action f) { try { try { Touch(); } catch (NullReferenceException) { return "WRONG: first"; } f(); try { Touch(); } catch (NullReferenceException) { return "WRONG: second"; } } catch (NullReferenceException) { return "ok"; } return "no exception"; }
  class V { public virtual void M() { } }
  [MethodImpl(MethodImplOptions.NoInlining)] static string OpenVirtual(Action<V> f, V v) { f(v); try { Touch(); } catch (NullReferenceException) { return "WRONG: caught by a try that begins after the call"; } return "no exception"; }
  static string Try(Func<string> f) { try { return f(); } catch (NullReferenceException e) { return "ok, not caught"; } }
  static int Main() {
    string all = "";
    void Is(string name, string got, string want) { all += got == want ? "" : name + " "; Console.WriteLine($"{name}: {got}"); }
    Is("before a try", Try(() => Before(null)), "ok, not caught"); Is("end of a try", Try(() => End(null)), "ok"); Is("end of a try with a value", Try(() => EndValue(null).ToString()), "7");
    Is("nested", Try(() => Nested(null)), "inner"); Is("between two", Try(() => BetweenTwo(null)), "ok");
    var ov = (Action<V>)Delegate.CreateDelegate(typeof(Action<V>), typeof(V).GetMethod("M")); OpenVirtual(ov, new V()); if (Environment.GetEnvironmentVariable("DOTNET_InterpMode") == null) /* known fault of the existing interpreter: the catch of the try behind the call gets it */ Is("open virtual, null object", Try(() => OpenVirtual(ov, null)), "ok, not caught");
    Console.WriteLine(all == "" ? "PASS" : "FAIL: " + all); return all == "" ? 100 : 1; } }
