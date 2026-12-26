"""Writes Frames.cs: a frame loop that calls thousands of methods per frame, and prints for each frame its time in ms and the methods compiled on the main thread"""
import pathlib


def write(directory, methods=4000, classes=800):
    o = ["using System; using System.Diagnostics; using System.Runtime; using System.Text; using System.Threading; using System.Runtime.CompilerServices;",
         "abstract class Node { public int State; public abstract int Update(int x); public virtual int Score() => State & 7; }"]
    for i in range(classes):
        o.append(f"sealed class N{i} : Node {{ public override int Update(int x) {{ State = (State * {i % 7 + 3} + x) ^ {i}; return State & 255; }} public override int Score() => (State + {i}) & 15; }}")
    for c in range(0, methods, 200):
        o.append(f"static class M{c // 200} {{")
        o += [f" [MethodImpl(MethodImplOptions.NoInlining)] static int A{i}(int x) {{ int s = x; for (int k = 0; k < 4; k++) s = s * {i % 11 + 3} + k; return s ^ {i}; }}" for i in range(c, c + 200)]
        o.append(" public static int Run(int x) { " + " ".join(f"x += A{i}(x);" for i in range(c, c + 200)) + " return x; }\n}")
    o.append("static class Program {\n static int Systems(int x) { " + " ".join(f"x = M{c}.Run(x);" for c in range(methods // 200)) + " return x; }")
    o.append(" static Node[] Make() { var a = new Node[%d]; %s return a; }" % (classes, " ".join(f"a[{i}] = new N{i}();" for i in range(classes))))
    o.append("""
 static int Frame(Node[] nodes, int n) {
  int x = n;
  for (int r = 0; r < 4; r++) { x = Systems(x); foreach (var a in nodes) x += a.Update(x) + a.Score(); }
  return x;
 }
 static int Main(string[] args) {
  int count = int.Parse(args[0]); double period = 1000.0 / int.Parse(args[1]);
  var time = new double[count]; var compiled = new long[count]; var nodes = Make(); int sum = 0;
  var clock = Stopwatch.StartNew(); double next = 0;
  for (int i = 0; i < count; i++) {
   while (clock.Elapsed.TotalMilliseconds < next) { if (next - clock.Elapsed.TotalMilliseconds > 3) Thread.Sleep(1); else Thread.SpinWait(20); }
   double start = clock.Elapsed.TotalMilliseconds; long jitted = JitInfo.GetCompiledMethodCount(true);
   sum += Frame(nodes, i);
   time[i] = clock.Elapsed.TotalMilliseconds - start; compiled[i] = JitInfo.GetCompiledMethodCount(true) - jitted;
   next = Math.Max(next + period, clock.Elapsed.TotalMilliseconds);
  }
  var s = new StringBuilder("sum " + sum + "\\n");
  for (int i = 0; i < count; i++) s.Append(FormattableString.Invariant($"{time[i]:F3} {compiled[i]}\\n"));
  Console.Write(s); return 0;
 }
}""")
    (pathlib.Path(directory) / "Frames.cs").write_text("\n".join(o), encoding="utf-8")


if __name__ == "__main__":
    write(".")
