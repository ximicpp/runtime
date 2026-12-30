using System; using System.Runtime.CompilerServices;
class MyException<T> : Exception { }
static class Program
{
    static bool AtLeast(int version, int wanted) => version >= wanted;
    static void Work() { }
    [MethodImpl(MethodImplOptions.NoInlining)] static void Test<T>(int a)
    {
        if (AtLeast(2, 3)) { try { Work(); Console.WriteLine(); } catch (MyException<T>) { Console.WriteLine("caught"); } }
    }
    static void Main(string[] a) { for (int i = 0; i < 3; i++) Test<string>(a.Length); Console.WriteLine("done"); }
}
