"""Writes Rest.cs: 4000 methods wait for call counting while a new method is called every <period> ms; prints the ms until nearly all of them are at tier 1.
Rest <period ms> <busy threads> <limit s>; run with DOTNET_TieredPGO=0, then each method is compiled exactly twice"""
import pathlib, sys


def write(directory, methods=4000, new=3000):
    o = ["using System; using System.Diagnostics; using System.Runtime; using System.Threading; using System.Runtime.CompilerServices;"]
    for name, n in (("M", methods), ("N", new)):
        for c in range(0, n, 200):
            o.append(f"static class {name}{c // 200} {{")
            o += [f" [MethodImpl(MethodImplOptions.NoInlining)] static int A{i}(int x) => (x * {i % 11 + 3}) ^ {i};" for i in range(c, c + 200)]
            o.append(f" public static void Init(Func<int, int>[] a) {{ {' '.join(f'a[{i}] = A{i};' for i in range(c, c + 200))} }}\n}}")
    o.append("static class Program { static volatile bool stop; static int sink;\n static int Main(string[] args) {")
    o.append(f"  int period = int.Parse(args[0]), busy = int.Parse(args[1]), limit = int.Parse(args[2]); var m = new Func<int, int>[{methods}]; var n = new Func<int, int>[{new}];")
    o.append("  " + " ".join(f"M{c}.Init(m);" for c in range(methods // 200)) + " " + " ".join(f"N{c}.Init(n);" for c in range(new // 200)))
    o.append("""  for (int i = 0; i < busy; i++) new Thread(() => { int s = 0; while (!stop) s++; sink = s; }) { IsBackground = true }.Start();
  Thread.Sleep(300); int x = 1; foreach (var f in m) x += f(x);
  long start = JitInfo.GetCompiledMethodCount(); var clock = Stopwatch.StartNew(); int called = 0; double next = period, half = -1, all = -1;
  while (clock.Elapsed.TotalSeconds < limit) {
   if (clock.Elapsed.TotalMilliseconds >= next && called < n.Length) { x += n[called++](x); next += period; }
   foreach (var f in m) x += f(x);
   long done = JitInfo.GetCompiledMethodCount() - start - called;
   if (half < 0 && done >= m.Length / 2) half = clock.Elapsed.TotalMilliseconds;
   if (done >= m.Length * 0.99) { all = clock.Elapsed.TotalMilliseconds; break; }
   Thread.Sleep(1);
  }
  stop = true; Console.WriteLine(FormattableString.Invariant($"{half:F0} {all:F0} {JitInfo.GetCompiledMethodCount() - start - called} {x}")); return 0;
 }
}""")
    (pathlib.Path(directory) / "Rest.cs").write_text("\n".join(o), encoding="utf-8")


if __name__ == "__main__":
    write(sys.argv[1])
