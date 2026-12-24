using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
class P {
  const MethodImplOptions N = MethodImplOptions.NoInlining;
  [DllImport("DoesNotExist")] static extern int Missing(int x);
  [MethodImpl(N)] static int CallMissing(int x) => Missing(x);
  [MethodImpl(N)] static int CallMissing2(int x) => CallMissing(x) + 1;
  [MethodImpl(N)] static int Throw(int x) => x == 0 ? throw new Exception("Test") : x;
  [MethodImpl(N)] static int Null(string s) => s.Length;
  [MethodImpl(N)] static int Finally(int x) { try { return CallMissing(x); } finally { Console.WriteLine("finally"); } }
  static int Main(string[] a) {
    switch (a[0]) {
      case "caught": for (int i = 0; i < 3; i++) try { CallMissing2(0); } catch (DllNotFoundException) { Console.WriteLine("caught"); } return 100;
      case "throw": return Throw(0);
      case "null": return Null(null);
      case "missing": return CallMissing(0);
      case "missing2": return CallMissing2(0);
      case "finally": return Finally(0);
      case "thread": { var t = new Thread(() => CallMissing(0)); t.Start(); t.Join(); return 1; } }
    return 2; } }
