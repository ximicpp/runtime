# Writes D0.cs .. D5.cs: libraries with M methods each, half of them generic over a struct of the library, and calls into the previous library
M = 2500
for k in range(6):
    o = ["using System; using System.Collections.Generic; using System.Runtime.CompilerServices;", f"namespace D{k};", "public struct S { public int A; public int B; }", "public static class All {",
         " [ModuleInitializer] internal static void Init() { Ready = 1; } public static int Ready;"]
    o.append(" public static int Run(int from, int to) { int r = 0; for (int i = from; i < to; i++) r += Table[i](i); return r; }")
    o.append(" static readonly Func<int, int>[] Table = {" + ", ".join(f"M{j}" for j in range(M)) + "};")
    for j in range(M):
        call = f" + D{k-1}.Shared.G<S>({j % 7})" if k and j % 50 == 0 else ""
        body = f"var l = new List<S>(); l.Add(new S {{ A = x }}); s += l.Count;" if j % 100 == 1 else ""
        o.append(f" [MethodImpl(MethodImplOptions.NoInlining)] static int M{j}(int x) {{ int s = 0; {body} for (int i = 0; i < 2000 + x % 7; i++) s += (x ^ i) % {j % 11 + 3}; return s{call}; }}")
    o.append("}"); o.append("public static class Shared { [MethodImpl(MethodImplOptions.NoInlining)] public static int G<T>(int x) => x + Unsafe.SizeOf<T>(); }")
    open(f"D{k}.cs", "w").write("\n".join(o))
