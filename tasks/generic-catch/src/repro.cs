using System; using System.Runtime.CompilerServices; using System.Threading;
class MyException<T> : Exception { }
static class Program
{
    static bool IsEnabled => false;
    static void Work() { }
    static void Test<T>()
    {
        if (IsEnabled)
        {
            try { Work(); Console.WriteLine(); }
            catch (MyException<T>) { Console.WriteLine("caught"); }
        }
    }
    static void Main()
    {
        for (int i = 0; i < 200; i++) { Test<string>(); Thread.Sleep(5); }
        Console.WriteLine("done");
    }
}
