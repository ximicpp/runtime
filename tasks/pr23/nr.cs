using System; using System.Runtime.CompilerServices;
class X { public int V; public int K = 77;
 void g1() { throw new Exception("a" + K); }                       // the JIT sees that it never returns
 [MethodImpl(MethodImplOptions.NoInlining)] void g2() { throw new Exception("a" + K); } // not seen
 [MethodImpl(MethodImplOptions.NoInlining)] void T1() { V = 1; g1(); }
 [MethodImpl(MethodImplOptions.NoInlining)] void T2() { V = 1; g2(); }
 static int Main(string[] a) { var x = new X(); try { if (a[0] == "1") x.T1(); else x.T2(); } catch (Exception e) { return e.Message == "a77" ? 100 : 3; } return 4; } }
