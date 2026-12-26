using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Runtime.CompilerServices; using System.Runtime.Loader;
public struct XS1 { public int A; public string B; } public struct XS2<T> : IEquatable<XS2<T>>, IComparable<XS2<T>> { public T A; public long B; public bool Equals(XS2<T> o) => true; public int CompareTo(XS2<T> o) => 0; } public class XC : IComparable<XC>, IEquatable<XC>, IDisposable { public int CompareTo(XC o) => 0; public bool Equals(XC o) => true; public void Dispose() { } } public enum XE : short { A }
public class AllTypes
{
    static StreamWriter OUT; static bool MAPS;
    // The interfaces in the order of the interface map, and the methods that implement them
    static void Tables(Type t) {
        var s = new System.Text.StringBuilder(t + " [" + t.Module.Name + "]"); Type[] all; try { all = t.GetInterfaces(); } catch (Exception e) { OUT.WriteLine(s + " " + e.GetType().Name); return; }
        foreach (var i in all) { s.Append("\n  ").Append(i); if (!MAPS || t.IsInterface || t.IsArray || t.ContainsGenericParameters) continue;
            try { foreach (var m in t.GetInterfaceMap(i).TargetMethods) s.Append(' ').Append(m == null ? "none" : m.DeclaringType + "." + m.Name + ":" + m.MetadataToken.ToString("x")); } catch (Exception e) { s.Append(' ').Append(e.GetType().Name); } }
        OUT.WriteLine(s); }
    static bool TR = Environment.GetEnvironmentVariable("XTR") != null; static string SKIP = Environment.GetEnvironmentVariable("XSKIP"); static int loaded, failed; static HashSet<Type> seen = new();
    static void L(Type t) { if (t == null) return; try { if (t.HasElementType) { L(t.GetElementType()); return; } if (t.IsGenericParameter || t.IsFunctionPointer) return; if (!seen.Add(t)) return; if (TR) { Console.WriteLine("L " + t); Console.Out.Flush(); } if (SKIP != null && System.Text.RegularExpressions.Regex.IsMatch(t.ToString(), SKIP)) return; _ = t.TypeHandle; loaded++; if (OUT != null) Tables(t); } catch (Exception e) { failed++; if (Environment.GetEnvironmentVariable("XERR") != null) Console.WriteLine("ERR " + t + ": " + e.GetType().Name + " " + e.Message.Split('\n')[0]); } }
    const BindingFlags F = BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static | BindingFlags.DeclaredOnly;
    static void Deep(Type t) {
        L(t); try { L(t.BaseType); } catch { } try { foreach (var i in t.GetInterfaces()) L(i); } catch { } try { foreach (var f in t.GetFields(F)) try { L(f.FieldType); } catch { } } catch { }
        try { foreach (var m in t.GetMethods(F)) { try { L(m.ReturnType); foreach (var p in m.GetParameters()) L(p.ParameterType); } catch { } try { if (m.GetMethodBody() is { } b) foreach (var v in b.LocalVariables) L(v.LocalType); } catch { } } } catch { } }
    static Type[][] Args(int n) { Type[] a = { typeof(int), typeof(string), typeof(XS1), typeof(XS2<string>), typeof(XC), typeof(XE), typeof(DateTime), typeof(object), typeof(XS2<int>) }; var r = new List<Type[]>(); 
        foreach (var x in a) r.Add(Enumerable.Repeat(x, n).ToArray()); if (n > 1) for (int s = 0; s < 6; s++) r.Add(Enumerable.Range(0, n).Select(i => a[(i * (s + 1) + s) % a.Length]).ToArray()); return r.ToArray(); }
    static int Main(string[] x) {
        // XOUT=file: write the interfaces of all types, XMAPS=1: also the methods that implement them
        if (Environment.GetEnvironmentVariable("XOUT") is { } o) OUT = new StreamWriter(o); MAPS = Environment.GetEnvironmentVariable("XMAPS") != null;
        // AllTypes FOLDER|FILE... : loads every type of the assemblies and several instantiations of each generic type
        var files = x.SelectMany(p => Directory.Exists(p) ? Directory.GetFiles(p, "*.dll").OrderBy(f => f, StringComparer.Ordinal).ToArray() : new[] { p }).ToArray(); var dirs = files.Select(Path.GetDirectoryName).Distinct().ToArray();
        AssemblyLoadContext.Default.Resolving += (c, n) => { foreach (var d in dirs) { var f = Path.Combine(d, n.Name + ".dll"); if (File.Exists(f)) return c.LoadFromAssemblyPath(f); } return null; };
        foreach (var f in files) {
            Assembly a; try { a = AssemblyLoadContext.Default.LoadFromAssemblyPath(Path.GetFullPath(f)); } catch { try { a = Assembly.Load(new AssemblyName(Path.GetFileNameWithoutExtension(f))); } catch { Console.WriteLine("not loaded " + Path.GetFileName(f)); continue; } }
            Type[] ts; try { ts = a.GetTypes(); } catch (ReflectionTypeLoadException e) { ts = e.Types.Where(t => t != null).ToArray(); if (Environment.GetEnvironmentVariable("XERR") != null) foreach (var q in e.LoaderExceptions) Console.WriteLine("ERR " + Path.GetFileName(f) + ": " + q.GetType().Name + " " + q.Message.Split('\n')[0]); }
            foreach (var t in ts) { Deep(t); if (t.IsGenericTypeDefinition) foreach (var g in Args(t.GetGenericArguments().Length)) { Type i; try { i = t.MakeGenericType(g); } catch { failed++; continue; } Deep(i); } } }
        OUT?.Dispose(); Console.WriteLine($"{files.Length} files, {loaded} types loaded, {failed} failed"); return 100; }
}
