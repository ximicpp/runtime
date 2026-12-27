"""gen.py <classes>: a program that calls about 14 new methods per class once, like the start of an application with a lot of code"""
import random, sys
r = random.Random(7)
n = int(sys.argv[1])
o = ["using System; using System.Collections.Generic; using System.Diagnostics; using System.Runtime; using System.Runtime.CompilerServices; using System.Runtime.Loader; using System.Threading;",
     "interface IPart { int Run(int x); string Name { get; } }"]
for c in range(n):
    o.append(f"sealed class C{c} : IPart {{ readonly Dictionary<int, string> map = new(); readonly List<int> list = new(); int sum; public string Name => \"c\" + {c};")
    calls = []
    for m in range(12):
        a, b = r.randint(1, 99), r.randint(3, 60)
        body = r.choice([
            f"for (int i = 0; i < {b}; i++) {{ if ((i & 3) == 0) list.Add(i ^ x); else sum += i * {a}; }} return list.Count + sum;",
            f"map[x & {b}] = Name; foreach (var p in map) sum += p.Value.Length + p.Key; return sum;",
            f"switch (x % 5) {{ case 0: sum += {a}; break; case 1: sum ^= x; break; case 2: list.Add({b}); break; case 3: sum -= {b}; break; default: sum = sum * 3 + 1; break; }} return sum;",
            f"var s = x.ToString(); foreach (char ch in s) sum = sum * 31 + ch; return s.Length > {b} ? -1 : sum;",
            f"try {{ checked {{ sum = (sum & 0xffff) * {a} + x; }} }} finally {{ list.Insert(0, sum & {b}); }} return list[0];",
            f"double d = x * 0.5; for (int i = 1; i < {b}; i++) d = d / i + {a}; sum += (int)d; return sum;"])
        o.append(f" int M{m}(int x) {{ {body} }}")
        calls.append(f"h = h * 31 + M{m}(h & 1023);")
    o.append(f" public int Run(int h) {{ {' '.join(calls)} return h; }} }}")
o.append("static class Program { [ThreadStatic] static int unused;")
size = 50
for g in range(0, n, size):
    o.append(f" [MethodImpl(MethodImplOptions.NoInlining)] static int Part{g // size}(int h) {{ " + " ".join(f"h = Do(new C{c}(), h);" for c in range(g, min(n, g + size))) + " return h; }")
o.append(""" static int Do(IPart p, int h) { h = p.Run(h); long end = Stopwatch.GetTimestamp() + Stopwatch.Frequency / 50000; while (Stopwatch.GetTimestamp() < end) { } return h; }
 static int Main(string[] a) {
  if (a[0] != "-") { ProfileOptimization.SetProfileRoot(System.IO.Path.GetDirectoryName(a[0])); ProfileOptimization.StartProfile(System.IO.Path.GetFileName(a[0])); }
  long start = Stopwatch.GetTimestamp(); int h = 1;""")
o += [f"  h = Part{g // size}(h);" for g in range(0, n, size)]
o.append("""  double ms = Stopwatch.GetElapsedTime(start).TotalMilliseconds;
  Console.WriteLine($"{h} {ms:F1} {JitInfo.GetCompilationTime(true).TotalMilliseconds:F1} {JitInfo.GetCompilationTime().TotalMilliseconds:F1} {JitInfo.GetCompiledMethodCount(true)}");
  if (a[0] != "-") ProfileOptimization.StartProfile(null);
  return 0; } }""")
print("\n".join(o))
