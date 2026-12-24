using System;
using System.Runtime.CompilerServices;

class Program
{
    [MethodImpl(MethodImplOptions.Synchronized | MethodImplOptions.NoInlining)]
    string Test<T>(T value) => typeof(T).Name + ":" + value;

    static void Main(string[] args)
    {
        var p = new Program();
        Console.WriteLine(p.Test("a"));
        Console.WriteLine(p.Test(new object()));
    }
}
