// Which function of the runtime called a precompiled method: the callee has the native stack captured. Also the state of the process's mitigations.
using System; using System.Runtime.InteropServices; using System.Text;
static unsafe class Stack
{
    [DllImport("kernel32")] static extern ushort RtlCaptureStackBackTrace(uint skip, uint count, IntPtr* frames, uint* hash);
    [DllImport("kernel32")] static extern IntPtr GetCurrentProcess();
    [DllImport("kernel32")] static extern IntPtr GetModuleHandleW([MarshalAs(UnmanagedType.LPWStr)] string name);
    [DllImport("kernel32")] static extern int GetProcessMitigationPolicy(IntPtr process, int policy, uint* value, nint size);
    [DllImport("dbghelp")] static extern uint SymSetOptions(uint options);
    [DllImport("dbghelp")] static extern int SymInitializeW(IntPtr process, [MarshalAs(UnmanagedType.LPWStr)] string path, int invade);
    [DllImport("dbghelp")] static extern int SymFromAddr(IntPtr process, ulong address, ulong* displacement, byte* symbol);
    static readonly IntPtr* s_frames = (IntPtr*)NativeMemory.AllocZeroed(64, 8); static int s_count;
    static void Take() { SLib.On = false; s_count = RtlCaptureStackBackTrace(0, 62, s_frames, null); }
    static string Name(IntPtr address)
    {
        byte* symbol = stackalloc byte[88 + 2000]; new Span<byte>(symbol, 2088).Clear(); *(uint*)symbol = 88; *(uint*)(symbol + 80) = 2000; ulong offset = 0;
        return SymFromAddr(GetCurrentProcess(), (ulong)address, &offset, symbol) != 0 ? Marshal.PtrToStringAnsi((IntPtr)(symbol + 84)) + "+0x" + offset.ToString("x") : "(managed code or unknown)";
    }
    static int s_i; static double s_d; static Big s_b;
    static void Int2(int n) { for (int i = 0; i < n; i++) s_i = SLib.Int2(i, 5); }
    static void Double2(int n) { double x = 1.5; for (int i = 0; i < n; i++) s_d = SLib.Double2(x, 2.5); }
    static void BigStruct(int n) { Big b = s_b; for (int i = 0; i < n; i++) s_i = SLib.Large(b); }
    static void BigResult(int n) { for (int i = 0; i < n; i++) s_b = SLib.Make(i); }
    static void Doubles9(int n) { double x = 1.5; for (int i = 0; i < n; i++) s_d = SLib.Doubles9(x, x, x, x, x, x, x, x, x); }
    static void Virtual(int n) { SLib.Base o = SLib.Create(); double x = 1.5; for (int i = 0; i < n; i++) s_d = o.Get(x); }
    static void Delegate(int n) { Func<double, double> f = SLib.Get; double x = 1.5; for (int i = 0; i < n; i++) s_d = f(x); }
    static void DelegateOfInstance(int n) { Func<double, double> f = SLib.Create().Get; double x = 1.5; for (int i = 0; i < n; i++) s_d = f(x); }
    static void Show(string name, Action<int> loop)
    {
        for (int i = 0; i < 200; i++) loop(50);
        System.Threading.Thread.Sleep(300); loop(1000000);
        SLib.On = true; loop(100);
        IntPtr module = GetModuleHandleW("coreclr.dll"); var all = new StringBuilder(); var names = new string[s_count];
        for (int i = 0; i < s_count; i++) { names[i] = Name(s_frames[i]); all.AppendLine($"    {i,2} {(long)s_frames[i]:x} coreclr.dll+0x{(long)s_frames[i] - (long)module:x} {names[i]}"); }
        // From the outside: the last of the outer frames of the executor is the one that ran the loop, the next frame made the call
        int executor = Array.FindLastIndex(names, x => x.Contains("InterpExecMethod"));
        Console.WriteLine($"{name,-32}{(executor > 0 ? names[executor - 1] : "?")}   then {(executor > 1 ? names[executor - 2] : "?")}");
        Console.Error.WriteLine($"{name}, {s_count} frames\n{all}");
    }
    static int Main(string[] args)
    {
        uint flow = 0, shadow = 0; int a = GetProcessMitigationPolicy(GetCurrentProcess(), 7, &flow, 4), b = GetProcessMitigationPolicy(GetCurrentProcess(), 15, &shadow, 4);
        Console.WriteLine($"Control Flow Guard: {(a == 0 ? "?" : (flow & 1) != 0 ? "on" : "off")} (0x{flow:x}), hardware shadow stack: {(b == 0 ? "?" : (shadow & 1) != 0 ? "on" : "off")} (0x{shadow:x})");
        if (args.Length == 0) return 100;
        SymSetOptions(6); Console.WriteLine("symbols: " + SymInitializeW(GetCurrentProcess(), args[0], 1)); SLib.Hook = Take;
        Show("2 int", Int2); Show("2 double", Double2); Show("struct of 24 bytes", BigStruct); Show("returns a struct of 24 bytes", BigResult); Show("9 double (always the stub)", Doubles9);
        Show("virtual, double", Virtual); Show("delegate, static method", Delegate); Show("delegate, instance method", DelegateOfInstance);
        return 100;
    }
}
