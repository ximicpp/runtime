using System; using System.Runtime.CompilerServices;
public delegate int StubFailDelegate(int a, int b);
public static unsafe class Q
{
    [MethodImpl(MethodImplOptions.NoInlining)] public static int StubFailCompiled(int a, int b) => a + b;
    [MethodImpl(MethodImplOptions.NoInlining)] public static void StubFailCompiledVoid(string s) { GC.KeepAlive(s); }
}
public class V { [MethodImpl(MethodImplOptions.NoInlining)] public virtual int StubFailVirtual(int a) => a; }
