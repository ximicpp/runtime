// app.exe (references lib V1)
using System;
using System.Runtime.CompilerServices;

class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Test() => C.F;

    static void Main(string[] args)
    {
        try
        {
            Console.WriteLine(Test());
        }
        catch (FieldAccessException)
        {
            Console.WriteLine("FieldAccessException");
        }
    }
}
