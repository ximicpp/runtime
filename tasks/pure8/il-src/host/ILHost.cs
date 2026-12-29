// ILHost <test.dll>: runs every [Fact] of an IL test; 100 = pass, 2 = no fact found
using System; using System.IO; using System.Linq; using System.Reflection; using System.Runtime.Loader; using System.Collections.Generic;
static class ILHost
{
    static int Main(string[] a)
    {
        string dll = Path.GetFullPath(a[0]), dir = Path.GetDirectoryName(dll), host = AppContext.BaseDirectory;
        AssemblyLoadContext.Default.Resolving += (c, n) => { foreach (var d in new[] { dir, host, Environment.GetEnvironmentVariable("ILHOST") }) { var p = Path.Combine(d ?? dir, n.Name + ".dll"); if (File.Exists(p)) return c.LoadFromAssemblyPath(p); } return null; };
        var asm = AssemblyLoadContext.Default.LoadFromAssemblyPath(dll); int n = 0, bad = 0;
        Type[] types; try { types = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { types = e.Types.Where(t => t != null).ToArray(); }
        var F = (BindingFlags)62; var ms = types.SelectMany(t => t.GetMethods(F)).Concat(asm.ManifestModule.GetMethods((BindingFlags)60)).ToList();
        foreach (var m in ms)
        {
            CustomAttributeData fact; IList<CustomAttributeData> L; try { L = m.GetCustomAttributesData(); } catch (Exception e) { Console.WriteLine($"attributes of {m.Name}: {e.Message}"); continue; }
            fact = L.FirstOrDefault(x => x.AttributeType.Name is "FactAttribute" or "ConditionalFactAttribute" or "TheoryAttribute"); if (fact == null || !m.IsStatic || m.ContainsGenericParameters || m.GetParameters().Length != 0) continue;
            n++; int r = 100;
            try
            {
                if (m.ReturnType == typeof(int)) r = m.CreateDelegate<Func<int>>()(); else if (m.ReturnType == typeof(void)) m.CreateDelegate<Action>()(); else { var o = m.Invoke(null, null); r = o is int i ? i : o is uint u ? (int)u : 100; }
            }
            catch (Exception e) { r = -1; Console.WriteLine($"{m.DeclaringType}.{m.Name}: {e}"); }
            if (r != 100) { bad++; Console.WriteLine($"{m.DeclaringType}.{m.Name} returned {r}"); }
        }
        Console.WriteLine($"facts {n}, failed {bad}"); return n == 0 ? 2 : bad > 0 ? 1 : 100;
    }
}
