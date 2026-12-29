// Set a breakpoint on line 14: it must stop there in every round, and a step over line 13 must end on line 14.
using System;

static class VolatileField
{
    static volatile int limit = 3;

    static int Main()
    {
        int count = 0;
        for (int i = 0; i < 3; i++)
        {
            count += i;
            if (limit > count)
            {
                count++;
            }
        }
        Console.WriteLine(count);
        return 100;
    }
}
