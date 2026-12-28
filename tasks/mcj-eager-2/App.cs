using System;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Runtime.Intrinsics.Arm;
using System.Runtime.Intrinsics.X86;
using System.Threading;
// App <directory> rec|play: calls four methods of the library, whose precompiled code was made for an instruction set that is switched off
public static class App
{
    static bool Now => RuntimeInformation.ProcessArchitecture == Architecture.Arm64 ? Dp.IsSupported : Avx2.IsSupported;
    public static int Main(string[] a)
    {
        ProfileOptimization.SetProfileRoot(a[0]);
        ProfileOptimization.StartProfile("p.mcj");
        Start();
        if (a[1] == "play") Thread.Sleep(3000);
        int wrong = Use();
        ProfileOptimization.StartProfile(null);
        return 100 + wrong;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Start() {}
    [MethodImpl(MethodImplOptions.NoInlining)] static int Use()
    {
        bool[] r = { Lib.A(), Lib.B(), Lib.C(), Lib.D() };
        int wrong = 0; foreach (bool b in r) if (b != Now) wrong++;
        Console.WriteLine($"supported now: {Now}; library: {string.Join(" ", r)}; wrong methods: {wrong}");
        return wrong;
    }
}
