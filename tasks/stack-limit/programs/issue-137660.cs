// The case of issue 137660, written from its description: a suspended runtime-async method with a frame of about 1 MB is resumed inline
// from SetResult() inside a method with a frame of about 400 KB (the interpreter keeps each struct twice). No recursion, the native stack is nearly empty.
// issue-137660 [thread] [caller]: "thread" runs it on a second thread; "small" as last argument: small caller frame, has to return 7 (exit 100).
using System; using System.Runtime.CompilerServices; using System.Runtime.InteropServices; using System.Threading; using System.Threading.Tasks;
[StructLayout(LayoutKind.Sequential, Size = 480_000)] struct Big { public long A; }
[StructLayout(LayoutKind.Sequential, Size = 200_000)] struct Mid { public long A; }
static class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)] static async Task<long> Suspended(Task t) { Big b = default; b.A = 7; await t; return b.A; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long Caller(TaskCompletionSource s, Task<long> t) { Mid m = default; m.A = 1; s.SetResult(); return t.IsCompleted ? t.Result + m.A - 1 : -1; }
    [MethodImpl(MethodImplOptions.NoInlining)] static long SmallCaller(TaskCompletionSource s, Task<long> t) { s.SetResult(); return t.IsCompleted ? t.Result : -1; }
    static long Go(bool small) { var s = new TaskCompletionSource(); var t = Suspended(s.Task); return small ? SmallCaller(s, t) : Caller(s, t); }
    static int Main(string[] a)
    {
        long r = 0; bool small = Array.IndexOf(a, "small") >= 0;
        if (Array.IndexOf(a, "thread") >= 0) { var t = new Thread(() => r = Go(small)); t.Start(); t.Join(); } else r = Go(small);
        Console.WriteLine($"returned {r}"); return r == 7 ? 100 : 101;
    }
}
