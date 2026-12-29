// ctl.dll LISTFILE: compile time of the methods in the list ("dll TAB type TAB method"), in this process, one after the other
using System; using System.IO; using System.Collections.Generic; using System.Diagnostics; using System.Reflection; using System.Runtime.CompilerServices;
static class Program { static int Main(string[] a) {
  var l = new List<RuntimeMethodHandle>(); long il = 0; var asm = new Dictionary<string, Assembly>();
  foreach (var line in File.ReadAllLines(a[0])) { var p = line.Split('\t'); if (!asm.TryGetValue(p[0], out var x)) asm[p[0]] = x = Assembly.LoadFrom(p[0]);
    foreach (var m in x.GetType(p[1]).GetMethods(BindingFlags.Static | BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly)) if (m.Name == p[2]) { l.Add(m.MethodHandle); il += m.GetMethodBody().GetILAsByteArray().Length; break; } }
  for (int i = 0; i < 50; i++) RuntimeHelpers.PrepareMethod(l[i]);
  var w = Stopwatch.StartNew(); for (int i = 50; i < l.Count; i++) RuntimeHelpers.PrepareMethod(l[i]); w.Stop();
  Console.WriteLine($"{l.Count - 50} methods, {il} bytes IL, {w.Elapsed.TotalMilliseconds:F1} ms"); return 100; } }
