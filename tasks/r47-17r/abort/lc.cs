using System;
using System.Runtime;
using System.Runtime.CompilerServices;
using System.Threading;
#pragma warning disable SYSLIB0046
// A thread abort that a catch swallows is raised again at the address the catch returns to. That address has to stay in
// the outer try, also if the block there only jumps away.
public static class LeaveCatch
{
    static volatile bool s_ready; static volatile int s_counter; static string s_trace;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Loop() { s_ready = true; while (true) { if ((++s_counter & 0xfffff) == 0) Thread.Sleep(0); } }

    // The target of the goto follows the outer try
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Near(bool abort)
    {
        try { try { if (abort) Loop(); } catch (ThreadAbortException) { s_trace += "inner "; goto Done; } }
        catch (ThreadAbortException) { s_trace += "outer "; }
    Done:
        s_counter = 1;
    }

    // Other code is in between
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Far(bool abort)
    {
        try { try { if (abort) Loop(); } catch (ThreadAbortException) { s_trace += "inner "; goto Done; } s_counter = 7; }
        catch (ThreadAbortException) { s_trace += "outer "; }
        s_counter = 2; if (!abort) s_counter = 3;
    Done:
        s_counter = 1;
    }

    // The goto leaves two outer try statements
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Two(bool abort)
    {
        try
        {
            try { try { if (abort) Loop(); } catch (ThreadAbortException) { s_trace += "inner "; goto Done; } s_counter = 7; }
            catch (ThreadAbortException) { s_trace += "middle "; goto Done; }
            s_counter = 8;
        }
        catch (ThreadAbortException) { s_trace += "outer "; }
        s_counter = 2; if (!abort) s_counter = 3;
    Done:
        s_counter = 1;
    }

    // The block the catch returns to contains a node, but no code
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Keep(object o, bool abort)
    {
        try
        {
            try { if (!abort) goto Mid; Loop(); } catch (ThreadAbortException) { s_trace += "inner "; }
            GC.KeepAlive(o);
            goto Done;
        }
        catch (ThreadAbortException) { s_trace += "outer "; goto Done; }
    Mid:
        s_counter = 2; if (o == null) s_counter = 3;
    Done:
        s_counter = 1;
    }

    // A finally between the two catches
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Finally(bool abort)
    {
        try
        {
            try { try { if (abort) Loop(); } catch (ThreadAbortException) { s_trace += "inner "; goto Done; } s_counter = 7; }
            finally { if (abort) s_trace += "finally "; }
            s_counter = 8;
        }
        catch (ThreadAbortException) { s_trace += "outer "; }
        s_counter = 2; if (!abort) s_counter = 3;
    Done:
        s_counter = 1;
    }

    static int Run(string name, Action<bool> f, string expected, int warm)
    {
        for (int i = 0; i < warm; i++) f(false);
        if (warm > 1) Thread.Sleep(300);
        for (int i = 0; i < warm; i++) f(false);
        s_trace = ""; s_ready = false;
        using CancellationTokenSource cts = new CancellationTokenSource();
        Thread t = new Thread(() => { while (!s_ready) Thread.Sleep(1); cts.Cancel(); }); t.Start();
        try { ControlledExecution.Run(() => f(true), cts.Token); s_trace += "completed"; }
        catch (OperationCanceledException) { s_trace += "canceled"; }
        t.Join();
        bool ok = s_trace == expected + "canceled";
        Console.WriteLine($"{name}: {s_trace} {(ok ? "ok" : "WRONG, expected " + expected + "canceled")}");
        return ok ? 0 : 1;
    }

    public static int Main(string[] args)
    {
        int warm = args.Length > 0 ? int.Parse(args[0]) : 0;
        int bad = Run("Near", Near, "inner outer ", warm) + Run("Far", Far, "inner outer ", warm) + Run("Two", Two, "inner middle outer ", warm)
            + Run("Keep", a => Keep("x", a), "inner outer ", warm) + Run("Finally", Finally, "inner finally outer ", warm);
        return bad == 0 ? 100 : 1;
    }
}
