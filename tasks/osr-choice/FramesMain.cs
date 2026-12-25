static class Program {
 // usage: Frames threads frames [frame ms]: every frame, the threads run their share of the 16 loops. Prints the time of each frame's work
 static void Main(string[] args) {
  int threads = int.Parse(args[0]), frames = int.Parse(args[1]); double period = args.Length > 2 ? double.Parse(args[2]) : 16, ms = 1000.0 / Stopwatch.Frequency;
  var sys = new Func<Ent[], float, int>[] { Sys.S300_0, Sys.S120_0, Sys.S40_0, Sys.S10_0, Sys.S300_1, Sys.S120_1, Sys.S40_1, Sys.S10_1, Sys.S300_2, Sys.S120_2, Sys.S40_2, Sys.S10_2, Sys.S300_3, Sys.S120_3, Sys.S40_3, Sys.S10_3 };
  var data = new Ent[threads][]; for (int t = 0; t < threads; t++) { var es = data[t] = new Ent[2000]; for (int i = 0; i < es.Length; i++) { es[i].Inv = new int[8]; es[i].Vx = i % 5; es[i].Team = i & 3; } }
  var start = new System.Threading.Barrier(threads); var end = new System.Threading.Barrier(threads); int sink = 0;
  void Share(int t) { for (int k = t; k < sys.Length; k += threads) sink ^= sys[k](data[t], 0.016f); }
  for (int t = 1; t < threads; t++) { int id = t; var th = new System.Threading.Thread(() => { for (int f = 0; f < frames; f++) { start.SignalAndWait(); Share(id); end.SignalAndWait(); } }); th.IsBackground = true; th.Start(); }
  var time = new double[frames];
  for (int f = 0; f < frames; f++) { long s = Stopwatch.GetTimestamp(); start.SignalAndWait(); Share(0); end.SignalAndWait(); time[f] = (Stopwatch.GetTimestamp() - s) * ms; while ((Stopwatch.GetTimestamp() - s) * ms < period) System.Threading.Thread.SpinWait(20); }
  Console.WriteLine(string.Join(" ", Array.ConvertAll(time, x => x.ToString("F2")))); if (sink == 1) Console.WriteLine();
 } }
