using System;
using System.Runtime.CompilerServices;
class Box<T>
{
    public T Value;
    public Box(T v) { Value = v; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static bool Filter(object o, string s) { GC.Collect(); return o != null && s.Length == 3; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static string Name(int i) { GC.Collect(); return "ab" + i; }
    [MethodImpl(MethodImplOptions.NoInlining)]
    public T Get(int a)
    {
        T local = Value;
        try
        {
            throw new InvalidOperationException();
        }
        catch (InvalidOperationException e) when (Filter(new T[] { Value }, Name(a)) &&
            Filter(e, Name(a + 1)))
        {
            a = 7;
        }
        return local;
    }
}
class P
{
    static int Main()
    {
        string x = new Box<string>("hello").Get(1);
        object y = new Box<object>(x).Get(2);
        int z = new Box<int>(5).Get(3);
        Console.WriteLine(x + y + z);
        return 100;
    }
}
