// The same P/Invoke called from places where a compiler may choose another form of the call. The native function waits until another
// thread has finished a collection: that is only possible if the runtime knows that the caller has left managed code. 0 = it waited in vain.
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading;
unsafe class P {
    [StructLayout(LayoutKind.Sequential)] struct PollFd { public int fd; public short events, revents; }
    [DllImport("libc")] static extern int pipe(int* fds);
    [DllImport("libc")] static extern nint write(int fd, byte* p, nint n);
    [DllImport("libc")] static extern nint read(int fd, byte* p, nint n);
    [DllImport("libc")] static extern int poll(PollFd* p, nuint n, int timeout);
    [DllImport("kernel32")] static extern uint WaitForSingleObject(nint h, uint timeout);
    static readonly bool Win = OperatingSystem.IsWindows(); static readonly AutoResetEvent Go = new(false), Ready = new(false); static int[] fds = new int[2]; static nint handle; static readonly EventWaitHandle Ev = new(false, EventResetMode.AutoReset);
    static volatile bool stop; static int zero; static object sink; const MethodImplOptions NI = MethodImplOptions.NoInlining;
    static void Collector() { while (true) { Go.WaitOne(); if (stop) return; Thread.Sleep(20); GC.Collect(); byte b = 1; if (Win) Ev.Set(); else write(fds[1], &b, 1); Ready.Set(); } }
    static PollFd Fd() => new PollFd { fd = fds[0], events = 1 };
    static void After(string name, int r) { Ready.WaitOne(); byte b; if (Win) { if (r == 0) Ev.WaitOne(); } else read(fds[0], &b, 1); Console.WriteLine($"{name} {r}"); }
    [MethodImpl(NI)] static int Direct(PollFd* p) { Go.Set(); return Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); }
    [MethodImpl(NI)] static int InFinally(PollFd* p) { int r = -1; try { sink = null; } finally { Go.Set(); r = Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); } return r; }
    [MethodImpl(NI)] static int InCatch(PollFd* p) { int r = -1; try { throw new Exception(); } catch (Exception) { Go.Set(); r = Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); } return r; }
    [MethodImpl(NI)] static int InFilter(PollFd* p) { int r = -1; try { throw new Exception(); } catch (Exception) when (Set(out r, p)) { } return r; }
    [MethodImpl(MethodImplOptions.AggressiveInlining)] static bool Set(out int r, PollFd* p) { Go.Set(); r = Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); return true; }
    [MethodImpl(NI)] static int InTry(PollFd* p) { try { Go.Set(); return Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); } catch (Exception) { return -1; } }
    [MethodImpl(NI)] static int InTryFinally(PollFd* p) { try { Go.Set(); return Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); } finally { sink = null; } }
    // The JIT expects that the block in front of a throw is rarely executed.
    [MethodImpl(NI)] static int Rare(PollFd* p) { if (zero == 0) { Go.Set(); int r = Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); throw new Exception(r.ToString()); } return 0; }
    [MethodImpl(NI | MethodImplOptions.NoOptimization)] static int NotOptimized(PollFd* p) { Go.Set(); return Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); }
    [MethodImpl(NI)] static int InLock(PollFd* p) { lock (Go) { Go.Set(); return Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(p, 1, 3000); } }
    delegate int PollD(PollFd* p, nuint n, int timeout); delegate uint WaitD(nint h, uint timeout); static PollD pollD = poll; static WaitD waitD = WaitForSingleObject;
    [MethodImpl(NI)] static int InDelegate(PollFd* p) { Go.Set(); return Win ? (waitD(handle, 3000) == 0 ? 1 : 0) : pollD(p, 1, 3000); }
    [MethodImpl(NI)] static int InPointer(PollFd* p) { delegate*<nint, uint, uint> w = &WaitForSingleObject; delegate*<PollFd*, nuint, int, int> q = &poll; Go.Set(); return Win ? (w(handle, 3000) == 0 ? 1 : 0) : q(p, 1, 3000); }
    class Cctor { public static int R; static Cctor() { PollFd f = Fd(); Go.Set(); R = Win ? (WaitForSingleObject(handle, 3000) == 0 ? 1 : 0) : poll(&f, 1, 3000); } }
    [MethodImpl(NI)] static int InCctor() => Cctor.R;
    static int Main(string[] args) {
        if (Win) handle = Ev.SafeWaitHandle.DangerousGetHandle(); else fixed (int* q = fds) pipe(q);
        var t = new Thread(Collector); t.Start(); bool reverse = args.Length > 0; // with an argument: the form of the handlers first
        for (int k = 0; k < 2; k++) {
            PollFd f = Fd(); if (!reverse) After("direct", Direct(&f)); After("finally", InFinally(&f)); After("catch", InCatch(&f)); After("filter", InFilter(&f)); After("direct", Direct(&f)); After("try", InTry(&f)); After("try finally", InTryFinally(&f));
            try { Rare(&f); } catch (Exception e) { After("rare", int.Parse(e.Message)); } After("not optimized", NotOptimized(&f)); After("lock", InLock(&f)); After("delegate", InDelegate(&f)); After("function pointer", InPointer(&f)); if (k == 0) After("static constructor", InCctor()); After("direct", Direct(&f)); }
        stop = true; Go.Set(); t.Join(); return 100; } }
