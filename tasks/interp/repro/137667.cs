using System;
using System.Runtime.CompilerServices;
using System.Threading;

[InlineArray(16384)]
struct Block
{
    int _e;
}

struct Big
{
    public Block Data;
    public Big(int x) { Data[0] = x; }
}

class Program
{
    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Consume(Big b) => b.Data[0];

    [MethodImpl(MethodImplOptions.NoInlining)]
    static int Test(int x)
    {
        int s = 0;
        s += Consume(new Big(x));
        s += Consume(new Big(x + 1));
        s += Consume(new Big(x + 2));
        s += Consume(new Big(x + 3));
        s += Consume(new Big(x + 4));
        s += Consume(new Big(x + 5));
        s += Consume(new Big(x + 6));
        s += Consume(new Big(x + 7));
        s += Consume(new Big(x + 8));
        s += Consume(new Big(x + 9));
        s += Consume(new Big(x + 10));
        s += Consume(new Big(x + 11));
        s += Consume(new Big(x + 12));
        s += Consume(new Big(x + 13));
        s += Consume(new Big(x + 14));
        s += Consume(new Big(x + 15));
        s += Consume(new Big(x + 16));
        s += Consume(new Big(x + 17));
        s += Consume(new Big(x + 18));
        s += Consume(new Big(x + 19));
        return s;
    }

    static void Main(string[] args)
    {
        int r = 0;
        var t = new Thread(() => r = Test(args.Length), 16 * 1024 * 1024);
        t.Start();
        t.Join();
        Console.WriteLine(r);
    }
}
