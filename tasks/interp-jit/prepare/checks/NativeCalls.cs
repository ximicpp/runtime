// Things that a program with many native calls and exceptions depends on:
//   gc     a garbage collection does not have to wait for a native method, however it is called,
//          and the error code of the system stays the same while the method that called gets new bytecode
//   abort  ControlledExecution can stop a loop, also through catch blocks
// Exit code 100: correct.
using System;
using System.Linq;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
#pragma warning disable SYSLIB0046, CS0420

// Not in the class of the test, so that its stubs are compiled when only the test is interpreted
static class Native
{
    [DllImport("kernel32", EntryPoint = "Sleep")] public static extern void SleepWindows(uint milliseconds);
    [DllImport("libc", EntryPoint = "usleep")] public static extern int SleepUnix(uint microseconds);
}

public static unsafe class NativeCalls
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Direct(uint milliseconds)
    {
        if (OperatingSystem.IsWindows()) Native.SleepWindows(milliseconds); else Native.SleepUnix(milliseconds * 1000);
    }

    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
    static void NotOptimized(uint milliseconds)
    {
        if (OperatingSystem.IsWindows()) Native.SleepWindows(milliseconds); else Native.SleepUnix(milliseconds * 1000);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Pointer(uint milliseconds)
    {
        if (OperatingSystem.IsWindows())
        {
            delegate*<uint, void> sleep = &Native.SleepWindows;
            sleep(milliseconds);
        }
        else
        {
            delegate*<uint, int> sleep = &Native.SleepUnix;
            sleep(milliseconds * 1000);
        }
    }

    static bool CollectsDuring(Action<uint> sleep)
    {
        for (int i = 0; i < 200; i++) sleep(0);
        Thread.Sleep(200); // the methods are being optimized
        for (int i = 0; i < 10; i++) // the thread may be late on a busy machine
        {
            int state = 0;
            var thread = new Thread(() => { NotOptimized(0); Volatile.Write(ref state, 1); sleep(500); Volatile.Write(ref state, 2); });
            thread.Start();
            while (Volatile.Read(ref state) == 0) Thread.Sleep(1);
            Thread.Sleep(50);
            GC.Collect();
            bool during = Volatile.Read(ref state) == 1;
            thread.Join();
            if (during) return true;
        }
        return false;
    }

    // The count of iterations makes the new bytecode between the two calls. Every T is a method of its own
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int ErrorCodeAfter<T>(int iterations) where T : struct
    {
        int sum = 0;
        Marshal.SetLastSystemError(4711);
        for (int i = 0; i < iterations; i++) sum += i;
        int code = Marshal.GetLastSystemError();
        return sum < 0 ? 0 : code;
    }

    static bool KeepsErrorCode()
    {
        Marshal.SetLastSystemError(1);
        Marshal.GetLastSystemError(); // both are ready to be called
        Func<int, int>[] methods = [ErrorCodeAfter<byte>, ErrorCodeAfter<sbyte>, ErrorCodeAfter<short>, ErrorCodeAfter<ushort>, ErrorCodeAfter<int>, ErrorCodeAfter<uint>, ErrorCodeAfter<long>, ErrorCodeAfter<ulong>, ErrorCodeAfter<char>, ErrorCodeAfter<float>, ErrorCodeAfter<double>, ErrorCodeAfter<bool>];
        int wrong = methods.Count(m => m(20000) != 4711);
        Console.WriteLine($"error code: {(wrong == 0 ? "correct" : $"WRONG in {wrong} of {methods.Length} methods")}");
        return wrong == 0;
    }

    static volatile bool s_ready, s_after;
    static volatile int s_counter;
    static string s_trace = "";

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Forever()
    {
        while (true) if ((++s_counter & 0xfffff) == 0) Thread.Sleep(0);
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void CatchInLoop()
    {
        int count = 0;
        try
        {
            while (true)
            {
                try { s_ready = true; Forever(); }
                catch (Exception) { s_trace += "catch "; if (++count == 3) break; }
            }
        }
        catch (Exception) { s_trace += "outer catch "; }
        s_after = true;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void CatchAll()
    {
        try { s_ready = true; Forever(); } catch (Exception) { s_trace += "catch "; }
        s_after = true;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void CatchInCaller()
    {
        try { CatchAll(); } catch (Exception) { s_trace += "caller "; }
        s_after = true;
    }

    static bool Aborts(Action action, string expected)
    {
        s_trace = ""; s_ready = s_after = false;
        var stop = new CancellationTokenSource();
        Task.Run(() => { while (!s_ready) Thread.Sleep(10); stop.Cancel(); });
        bool canceled = false;
        try { ControlledExecution.Run(action, stop.Token); } catch (OperationCanceledException) { canceled = true; }
        bool ok = canceled && !s_after && s_trace == expected;
        Console.WriteLine($"{action.Method.Name}: {(ok ? "correct" : $"WRONG, canceled {canceled}, continued {s_after}, trace '{s_trace}'")}");
        return ok;
    }

    static int Main(string[] args)
    {
        bool ok = true;
        if (args[0] == "gc")
        {
            foreach (var (name, sleep) in new (string, Action<uint>)[] { ("direct", Direct), ("pointer", Pointer) })
            {
                bool during = CollectsDuring(sleep);
                Console.WriteLine($"{name}: {(during ? "correct" : "WRONG, a garbage collection had to wait for a native method")}");
                ok &= during;
            }
            ok &= KeepsErrorCode();
        }
        else
        {
            // The jitted code of 11.0.1 can get CatchInLoop wrong (dotnet/runtime 135637), so it is only run by the interpreter
            ok &= Aborts(CatchAll, "catch ");
            ok &= Aborts(CatchInCaller, "catch caller ");
            if (args.Length == 1) ok &= Aborts(CatchInLoop, "catch outer catch ");
        }
        return ok ? 100 : 1;
    }
}
