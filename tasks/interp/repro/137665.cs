using System;
using System.Runtime.CompilerServices;

[InlineArray(64 * 1024 * 1024)]
struct Large { byte b; }

class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Test() => RuntimeHelpers.IsReferenceOrContainsReferences<Large>();

    static void Main(string[] args)
    {
        Console.WriteLine(Test());
    }
}
