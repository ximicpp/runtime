using System; using System.Reflection;
static class C { static int Main(string[] a) { var t = Assembly.LoadFrom(a[0]).GetType("Runtime_140115");
 foreach (var n in new[] { "LoadAfterJoin", "LoadAfterRemainder" }) { var m = t.GetMethod(n, BindingFlags.NonPublic | BindingFlags.Static); Console.WriteLine($"{n}: cond false {m.Invoke(null, new object[] { (byte)5, false })}, cond true {m.Invoke(null, new object[] { (byte)5, true })}   (right: 0, 1)"); } return 100; } }
