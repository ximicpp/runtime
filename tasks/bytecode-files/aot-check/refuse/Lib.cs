using System; using System.Collections.Generic; using System.Runtime.CompilerServices;
public struct Pair { public int A, B; 
#if V2
 public long Extra;
#endif
 public int C; public int Sum() => A + B + C; }
public class Shape { public virtual int Area() => 1; public static int Count = 5; [ThreadStatic] public static int PerThread; [ThreadStatic] public static object Boxed;
#if V2
 public virtual int Added() => 7;
#endif
 public virtual int Edge() => 3; }
public sealed class Square : Shape { public int Side; public Square(int s) { Side = s; Count++; } public override int Area() => Side * Side; public override int Edge() => Side; }
public static class Lib {
#if V2
 public static int Version() => 2; public const int K = 20;
#else
 public static int Version() => 1; public const int K = 10;
#endif
 public static T Pick<T>(IList<T> l, int i) => l[i % l.Count];
 public static int Scale(int x) => x * K;
 [MethodImpl(MethodImplOptions.NoInlining)] public static int Far(int x) => x + K;
 public static readonly Dictionary<string, int> Names = new() { ["one"] = 1, ["two"] = 2 };
}
