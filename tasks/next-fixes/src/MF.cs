using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
static unsafe class MF {
  [MethodImpl(MethodImplOptions.NoInlining)] static long Stub(byte* s, int radix) => MFN.Stub(s, radix).P - s;
  [MethodImpl(MethodImplOptions.NoInlining)] static long Direct(byte* s, int radix) => MFN.Direct(s, radix).P - s;
  static int Main(string[] a) {
    if (!OperatingSystem.IsWindows()) { Console.WriteLine("Windows only"); return 100; }
    int bad=0; ReadOnlySpan<byte> t="12x\0"u8; fixed (byte* p=t) for (int i=0;i<100;i++) { long r = a[0]=="stub" ? Stub(p,10) : Direct(p,10); if (r!=2) { bad++; if (bad==1) Console.WriteLine($"WRONG {r} instead of 2"); } }
    Console.WriteLine($"bad={bad}"); return bad==0?100:1;
  }
}
