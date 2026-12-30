// phase.dll LEVELS OFFSET: LEVELS nested calls native -> managed -> native, with the stack moved down by OFFSET bytes first. Exit 100 = all levels ran
using System; using System.Runtime.InteropServices;
unsafe class P { [DllImport("phaselib")] static extern int phase(delegate* unmanaged<int, int> f, int a, int offset);
 [UnmanagedCallersOnly] static int So(int a) { return a <= 0 ? 0 : 1 + ((delegate* unmanaged<int, int>)&So)(a - 1); }
 static int Main(string[] args) { int n = int.Parse(args[0]); return phase(&So, n, int.Parse(args[1])) == n ? 100 : 1; } }
