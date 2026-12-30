using System; using System.Runtime.CompilerServices;
public class MM { public static int x; [ModuleInitializer] internal static void Init() { throw new InvalidOperationException("mod"); } [MethodImpl(MethodImplOptions.NoInlining)] public static void M() { x++; } [MethodImpl(MethodImplOptions.NoInlining)] public void I() { x++; } public virtual void V() { x++; } }
