using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices;
unsafe class P {
 [DllImport("libc")] static extern void* mmap(void* a, nint n, int prot, int flags, int fd, nint off); [DllImport("kernel32")] static extern void* VirtualAlloc(void* a, nint n, int type, int protect);
 const long B = 0x10000000; static readonly byte* T = (byte*)(OperatingSystem.IsWindows() ? VirtualAlloc((void*)B, 65536, 0x3000, 4) : mmap((void*)B, 65536, 3, 0x22 | 0x10, -1, 0));
 [MethodImpl(MethodImplOptions.NoInlining)] static int A(long i) => *(byte*)(B + i); [MethodImpl(MethodImplOptions.NoInlining)] static int C(long i) => T[i]; [MethodImpl(MethodImplOptions.NoInlining)] static void S(long i, int v) { ((int*)B)[i] = v; } [MethodImpl(MethodImplOptions.NoInlining)] static int L(int n) { int s = 0; for (int i = 0; i < n; i++) s += ((int*)B)[i]; return s; }
 static void Try(string n, Func<int> f) { try { Console.WriteLine($"{n} {f()}"); } catch (Exception e) { Console.WriteLine($"{n} {e.GetType().Name}"); } }
 static void Main() { System.Environment.ExitCode = 100; if ((long)T != B) { Console.WriteLine("no map"); return; } T[0] = 7; T[1] = 8; Try("const base, i=1", () => A(1)); Try("const base, i=0", () => A(0)); Try("static readonly base, i=0", () => C(0)); Try("store i=0", () => { S(0, 5); return T[0]; }); Try("loop", () => L(4)); }
}
