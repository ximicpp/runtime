using System; using System.IO; using System.Reflection; using System.Reflection.Emit; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
// The same native function is called by bytecode from a file and by bytecode that is compiled on the device (a DynamicMethod is
// never in a file). Every call must tell the runtime that the thread runs native code.
public unsafe delegate int D(int* s, int* d, int limitMs);
public static unsafe class Program
{
    static int L = 300, X, Last, Wrong, Calls; static int* s_started, s_done; static volatile int s_stop, s_collected; static string s_order = ""; static object s_keep;
    [MethodImpl(MethodImplOptions.NoInlining)] static void Throw() => throw new InvalidOperationException();
    static void Collector()
    {
        while (s_stop == 0)
        {
            if (Volatile.Read(ref *s_started) == 1) { Volatile.Write(ref *s_started, 0); GC.Collect(0); Volatile.Write(ref *s_done, 1); }
            else Thread.Sleep(0);
        }
    }
    static void One(string kind, string place, int result) { Calls++; while (Volatile.Read(ref *s_done) == 0) Thread.Sleep(0); if (result != 1) { Wrong++; Console.WriteLine($"NO TRANSITION: {kind}, {place}"); } Volatile.Write(ref *s_done, 0); }
    static D Emit(int i)
    {
        var dm = new DynamicMethod("d" + i, typeof(int), new[] { typeof(int*), typeof(int*), typeof(int) }, typeof(Program).Module, true); var il = dm.GetILGenerator();
        il.Emit(OpCodes.Ldarg_0); il.Emit(OpCodes.Ldarg_1); il.Emit(OpCodes.Ldarg_2); il.Emit(OpCodes.Call, typeof(Lib).GetMethod("P" + i)); il.Emit(OpCodes.Ret); return dm.CreateDelegate<D>();
    }
    static void Pair(string kind, int i, bool deviceFirst, delegate*<int*, int*, int> file)
    {
        D device = Emit(i);
        for (int k = 0; k < 4; k++)
        {
            if (deviceFirst) One(kind, "compiled on the device", device(s_started, s_done, L));
            One(kind, "file", file(s_started, s_done));
            if (!deviceFirst) One(kind, "compiled on the device", device(s_started, s_done, L));
        }
    }
    static nint Resolve(string name, Assembly a, DllImportSearchPath? p)
    {
        s_order += "found "; var t = new Thread(() => { GC.Collect(); s_collected++; }); t.Start(); t.Join(); // while this thread looks for the function
        for (int i = 0; i < 100; i++) s_keep = new byte[1000];
        return NativeLibrary.Load(Path.Combine(AppContext.BaseDirectory, "libunm.so"));
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static string Text(int n) => new string('x', n);
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallQuick(int a) { string s = Text(a); s_order += "started "; return Lib.Quick(a, 1) + s.Length; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int CallSlow(int a) { string s = Text(a); s_order += "started "; return Lib.Slow(a, 1) + s.Length; }
    public static int Main()
    {
        NativeLibrary.SetDllImportResolver(typeof(Lib).Assembly, Resolve);
        // SuppressGCTransition: the function must be found before the method starts, the call itself can't look for it
        int a = CallQuick(5); string quick = s_order; s_order = ""; int b = CallSlow(7); Console.WriteLine($"SuppressGCTransition: {quick}{a}; others: {s_order}{b}; {s_collected} collections");
        s_started = (int*)NativeMemory.AllocZeroed(256); s_done = s_started + 32; var t = new Thread(Collector); t.Start();
        Pair("Normal", 0, false, &F0);
        Pair("Normal", 1, true, &F1);
        Pair("Finally", 2, false, &F2);
        Pair("Finally", 3, true, &F3);
        Pair("Catch", 4, false, &F4);
        Pair("Catch", 5, true, &F5);
        Pair("Filter", 6, false, &F6);
        Pair("Filter", 7, true, &F7);
        Pair("Delegate", 8, false, &F8);
        Pair("Delegate", 9, true, &F9);
        Pair("Pointer", 10, false, &F10);
        Pair("Pointer", 11, true, &F11);
        Pair("Reflection", 12, false, &F12);
        Pair("Reflection", 13, true, &F13);
        Pair("Generic", 14, false, &F14);
        Pair("Generic", 15, true, &F15);
        Pair("Lambda", 16, false, &F16);
        Pair("Lambda", 17, true, &F17);
        Pair("Tail", 18, false, &F18);
        Pair("Tail", 19, true, &F19);
        s_stop = 1; t.Join(); Console.WriteLine($"{Calls} calls, {Wrong} without a transition"); return Wrong == 0 ? 100 : 1;
    }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F0(int* s, int* d) { return Lib.P0(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F1(int* s, int* d) { return Lib.P1(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F2(int* s, int* d) { try { X++; } finally { Last = Lib.P2(s, d, L); } return Last; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F3(int* s, int* d) { try { X++; } finally { Last = Lib.P3(s, d, L); } return Last; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F4(int* s, int* d) { try { Throw(); } catch (InvalidOperationException) { Last = Lib.P4(s, d, L); } return Last; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F5(int* s, int* d) { try { Throw(); } catch (InvalidOperationException) { Last = Lib.P5(s, d, L); } return Last; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F6(int* s, int* d) { try { Throw(); } catch (InvalidOperationException) when ((Last = Lib.P6(s, d, L)) >= 0) { X++; } return Last; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F7(int* s, int* d) { try { Throw(); } catch (InvalidOperationException) when ((Last = Lib.P7(s, d, L)) >= 0) { X++; } return Last; }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F8(int* s, int* d) { D f = Lib.P8; return f(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F9(int* s, int* d) { D f = Lib.P9; return f(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F10(int* s, int* d) { delegate*<int*, int*, int, int> f = &Lib.P10; return f(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F11(int* s, int* d) { delegate*<int*, int*, int, int> f = &Lib.P11; return f(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F12(int* s, int* d) { return (int)typeof(Lib).GetMethod("P12").Invoke(null, new object[] { Pointer.Box(s, typeof(int*)), Pointer.Box(d, typeof(int*)), L }); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F13(int* s, int* d) { return (int)typeof(Lib).GetMethod("P13").Invoke(null, new object[] { Pointer.Box(s, typeof(int*)), Pointer.Box(d, typeof(int*)), L }); }
    static int G14<T>(int* s, int* d) where T : class { if (typeof(T) == typeof(string)) X++; return Lib.P14(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F14(int* s, int* d) { return G14<string>(s, d); }
    static int G15<T>(int* s, int* d) where T : class { if (typeof(T) == typeof(string)) X++; return Lib.P15(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F15(int* s, int* d) { return G15<string>(s, d); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F16(int* s, int* d) { nint a = (nint)s, b = (nint)d; Func<int> f = () => Lib.P16((int*)a, (int*)b, L); return f(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F17(int* s, int* d) { nint a = (nint)s, b = (nint)d; Func<int> f = () => Lib.P17((int*)a, (int*)b, L); return f(); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F18(int* s, int* d) { return X < 0 ? 0 : Lib.P18(s, d, L); }
    [MethodImpl(MethodImplOptions.NoInlining)] static int F19(int* s, int* d) { return X < 0 ? 0 : Lib.P19(s, d, L); }
}
