using System; using System.IO; using System.Runtime; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
// The program says where its native library is after it has started the profile. The thread that prepares methods of the profile in the
// background must not look for native functions before that: it would find the other library, and the result stays.
public static unsafe class Program
{
    [DllImport("libunm.so", EntryPoint = "Marked"), SuppressGCTransition] static extern int Quick(int x);
    [DllImport("libunm.so", EntryPoint = "Marked")] static extern int Slow(int x);
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallQuick(int x) => Quick(x);
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallSlow(int x) => Slow(x);
    public static int Main(string[] a)
    {
        ProfileOptimization.SetProfileRoot(a[0]); ProfileOptimization.StartProfile("later.prof"); Thread.Sleep(500);
        nint right = NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, "right", "libunm.so")); ((delegate* unmanaged<int, int>)NativeLibrary.GetExport(right, "Mark"))(100);
        NativeLibrary.SetDllImportResolver(typeof(Program).Assembly, (name, assembly, path) => right);
        int quick = CallQuick(1), slow = CallSlow(2); ProfileOptimization.StartProfile(null);
        Console.WriteLine($"{quick} {slow}"); return quick == 101 && slow == 102 ? 100 : 1;
    }
}
