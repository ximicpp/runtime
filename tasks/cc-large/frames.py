"""Writes Frames.cs: a frame loop in a program with many methods, of which every tenth one is called often.

The first frame calls every method once. After that, a frame calls the often used methods 40 times each, and one eighth of the others
once. An often used method therefore reaches the threshold of 30 calls in the frame in which its call counter was installed, also while
the background thread still installs the others. The others don't reach it within 200 frames."""
import pathlib


def write(directory, methods, name="Frames.cs"):
    o = ["using System; using System.Diagnostics; using System.Globalization; using System.Runtime; using System.Text; using System.Threading; using System.Runtime.CompilerServices;"]
    for c in range(0, methods, 200):
        o.append(f"static class M{c // 200} {{")
        o += [f" [MethodImpl(MethodImplOptions.NoInlining)] static int A{i}(int x) => (x * {i % 11 + 3} + {i % 7}) ^ {i};" for i in range(c, c + 200)]
        hot = " ".join(f"x = A{i}(x);" for i in range(c, c + 200, 10))
        cold = [" ".join(f"x = A{i}(x);" for i in range(c, c + 200) if i % 10 and i % 8 == g) for g in range(8)]
        o.append(f" public static int All(int x) {{ {' '.join(f'x = A{i}(x);' for i in range(c, c + 200))} return x; }}")
        o.append(f" public static int Hot(int x) {{ {hot} return x; }}")
        o.append(" public static int Cold(int x, int g) { switch (g) { " + " ".join(f"case {g}: {t} break;" for g, t in enumerate(cold)) + " } return x; }\n}")
    parts = range(methods // 200)
    o.append("static class Program {")
    o.append(" static int All(int x) { " + " ".join(f"x = M{c}.All(x);" for c in parts) + " return x; }")
    o.append(" static int Hot(int x) { " + " ".join(f"x = M{c}.Hot(x);" for c in parts) + " return x; }")
    o.append(" static int Cold(int x, int g) { " + " ".join(f"x = M{c}.Cold(x, g);" for c in parts) + " return x; }")
    o.append("""
 static int Frame(int n) {
  if (n == 0) return Cold(Hot(All(1)), 0);
  int x = Cold(n, n % 8);
  for (int r = 0; r < 40; r++) x = Hot(x);
  return x;
 }
 static int Main(string[] args) {
  int count = int.Parse(args[0]); double period = 1000.0 / int.Parse(args[1]);
  var time = new double[count]; var compiled = new long[count]; int sum = 0;
  var clock = Stopwatch.StartNew(); double next = 0;
  for (int i = 0; i < count; i++) {
   while (clock.Elapsed.TotalMilliseconds < next) { if (next - clock.Elapsed.TotalMilliseconds > 3) Thread.Sleep(1); else Thread.SpinWait(20); }
   double start = clock.Elapsed.TotalMilliseconds; long jitted = JitInfo.GetCompiledMethodCount(true);
   sum += Frame(i);
   time[i] = clock.Elapsed.TotalMilliseconds - start; compiled[i] = JitInfo.GetCompiledMethodCount(true) - jitted;
   next = Math.Max(next + period, clock.Elapsed.TotalMilliseconds);
  }
  var s = new StringBuilder("sum " + sum + "\\n");
  for (int i = 0; i < count; i++) s.Append(FormattableString.Invariant($"{time[i]:F3} {compiled[i]}\\n"));
  Console.Write(s); return 0;
 }
}""")
    (pathlib.Path(directory) / name).write_text("\n".join(o), encoding="utf-8")
