using System; using System.Collections.Generic; using System.IO; using System.Linq; using System.Reflection; using System.Runtime.CompilerServices; using System.Threading;
// sweep.dll PART PARTS: PrepareMethod for all methods of the framework (every PARTSth), generic ones over object/int
class S { static int Main(string[] a) {
  int part = int.Parse(a[0]), parts = int.Parse(a[1]), n = 0, ok = 0, bad = 0; string dir = Path.GetDirectoryName(typeof(object).Assembly.Location);
  foreach (string f in Directory.GetFiles(dir, "*.dll").OrderBy(x => x, StringComparer.Ordinal)) { Assembly asm; try { asm = Assembly.Load(new AssemblyName(Path.GetFileNameWithoutExtension(f))); } catch { continue; }
    Type[] ts; try { ts = asm.GetTypes(); } catch (ReflectionTypeLoadException e) { ts = e.Types.Where(t => t != null).ToArray(); } catch { continue; }
    foreach (Type t0 in ts) { Type t = t0; 
      const BindingFlags all = BindingFlags.DeclaredOnly | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance | BindingFlags.Static;
      MethodBase[] ms; try { if (t.IsGenericTypeDefinition) t = t.MakeGenericType(t.GetGenericArguments().Select(x => typeof(int)).ToArray()); ms = t.GetMethods(all).Cast<MethodBase>().Concat(t.GetConstructors(all)).ToArray(); } catch { continue; }
      foreach (MethodBase m0 in ms) { if (n++ % parts != part) continue; MethodBase m = m0; try { if (m.IsAbstract || (m.Attributes & MethodAttributes.PinvokeImpl) != 0 || (m.GetMethodImplementationFlags() & (MethodImplAttributes.CodeTypeMask | MethodImplAttributes.InternalCall)) != 0 || m.GetMethodBody() == null) continue; // GetMethodBody asserts in a Checked runtime for a method without IL
          if (m.IsGenericMethodDefinition) m = ((MethodInfo)m).MakeGenericMethod(m.GetGenericArguments().Select(x => typeof(int)).ToArray());
          if (t.IsGenericType) RuntimeHelpers.PrepareMethod(m.MethodHandle, t.GetGenericArguments().Select(x => x.TypeHandle).Concat(m.IsGenericMethod ? m.GetGenericArguments().Select(x => x.TypeHandle) : new RuntimeTypeHandle[0]).ToArray());
          else if (m.IsGenericMethod) RuntimeHelpers.PrepareMethod(m.MethodHandle, m.GetGenericArguments().Select(x => x.TypeHandle).ToArray());
          else RuntimeHelpers.PrepareMethod(m.MethodHandle); ok++; } catch (Exception) { bad++; } } } }
  Console.WriteLine($"part {part}: {n / parts} methods, {ok} prepared, {bad} not"); return 100; } }
