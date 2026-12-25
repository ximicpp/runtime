// One call of a hot loop at startup: how long until the work is done, and does OSR code take over?
using System; using System.Diagnostics;
static class P {
  static double Work(double[] a, int n, double limit) { double s = 0; for (int i = 0; i < n; i++) { int k = i & 1023; double x = a[k]; if (x > limit) s += x * 1.0001; else s -= x; a[k] = x * 0.999 + 0.0005; } return s; }
  static void Main(string[] args) { int n = int.Parse(args[0]); var a = new double[1024]; for (int i = 0; i < 1024; i++) a[i] = (i * 37 % 1024) / 1024.0;
    long t = Stopwatch.GetTimestamp(); double r = Work(a, n, double.Parse(args[1], System.Globalization.CultureInfo.InvariantCulture)); Console.WriteLine($"{(Stopwatch.GetTimestamp() - t) * 1000.0 / Stopwatch.Frequency:F2} {(r > 1e300 ? 1 : 0)}"); } }
