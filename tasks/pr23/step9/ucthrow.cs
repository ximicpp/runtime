using System; using System.Runtime.InteropServices;
unsafe class P { static int n;
 [UnmanagedCallersOnly] static int T(int a) { try { if (a == 1) throw new InvalidOperationException("from the method"); return a; } finally { n++; Console.WriteLine("finally " + n); } }
 static int Main(string[] args) { delegate* unmanaged<int, int> t = &T; Console.WriteLine(t(5)); AppDomain.CurrentDomain.UnhandledException += (s, e) => Console.WriteLine("unhandled " + e.IsTerminating); try { t(1); } catch (Exception e) { Console.WriteLine("caught " + e.Message); } return 100; } }
