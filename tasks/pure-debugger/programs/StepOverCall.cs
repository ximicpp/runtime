// C# compiled with optimization (-optimize+), loaded while a debugger is attached.
// Set a breakpoint on line 15 and step over it: the next stop must be line 16.
using System;
using System.Runtime.CompilerServices;

static class StepOverCall
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Twice(int x) => x + x;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Next(int x)
    {
        // The compiler keeps y on the evaluation stack, so the stack isn't empty at the start of line 16
        int y = Twice(x);
        return y + 1;
    }

    static int Main()
    {
        int sum = 0;
        for (int i = 0; i < 4; i++)
        {
            sum += Next(i);
        }
        Console.WriteLine(sum);
        return 100;
    }
}
