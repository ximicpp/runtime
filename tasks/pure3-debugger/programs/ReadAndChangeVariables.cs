using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

enum Color { Red, Green, Blue }
struct Small { public byte B; public short S; }
struct Big { public long A; public double D; public string Text; public Small Inner; }
class Node { public int Value; public string Name; public Node Next; public int Twice => Value * 2; public int Add(int x) => Value + x; }
class Box<T> { public T Item; public string Show(T other) { T mine = Item; return mine + "/" + other; } }

static class Program
{
    static int counter = 3;

    [MethodImpl(MethodImplOptions.NoInlining)]
    static string Numbers(sbyte a1, byte a2, short a3, ushort a4, int a5, uint a6, long a7, ulong a8, float a9, double a10, char a11, bool a12)
    {
        sbyte l1 = a1; byte l2 = a2; short l3 = a3; ushort l4 = a4; int l5 = a5; uint l6 = a6; long l7 = a7; ulong l8 = a8; float l9 = a9; double l10 = a10; char l11 = a11; bool l12 = a12;
        nint l13 = 13; Color l14 = Color.Green; decimal l15 = 1.5m;
        string s = "";
        s += l1 + " " + l2 + " " + l3 + " " + l4 + " " + l5 + " " + l6 + " " + l7 + " " + l8 + " " + l9 + " " + l10 + " " + l11 + " " + l12 + " " + l13 + " " + l14 + " " + l15;
        s += " | " + a1 + " " + a2 + " " + a3 + " " + a4 + " " + a5 + " " + a6 + " " + a7 + " " + a8 + " " + a9 + " " + a10 + " " + a11 + " " + a12;
        return s;
    }

    [MethodImpl(MethodImplOptions.NoInlining)]
    static string Objects(Node node, Big big, ref int byRef, in Small small, int[] array)
    {
        Node local = node.Next;
        Big copy = big;
        string text = "text";
        object boxed = 42;
        int? some = 5;
        int? none = null;
        (int, string) pair = (1, "one");
        copy.Inner.B++;
        string s = local.Value + local.Name + copy.A + copy.D + copy.Text + copy.Inner.B + text + boxed + some + none + pair;
        s += " | " + node.Value + big.A + byRef + small.S + array[1] + node.Twice;
        return s;
    }

    static string Closure(int start)
    {
        int captured = start;
        Func<int, int> f = x =>
        {
            int inner = x + captured;
            return inner + captured;
        };
        int r = f(10);
        return r + " " + captured;
    }

    static async Task<int> Later(int x)
    {
        int before = x + 1;
        await Task.Yield();
        int after = before * 2;
        return after + before;
    }

    static IEnumerable<int> Items(int n)
    {
        int total = 0;
        for (int i = 0; i < n; i++)
        {
            total += i;
            yield return total;
        }
    }

    static int Main()
    {
        Console.WriteLine(Numbers(-1, 2, -3, 4, -5, 6, -7, 8, 9.5f, 10.25, 'k', true));
        int number = 77;
        Node chain = new Node { Value = 1, Name = "first", Next = new Node { Value = 2, Name = "second" } };
        Big big = new Big { A = 11, D = 2.5, Text = "big", Inner = new Small { B = 7, S = 8 } };
        Console.WriteLine(Objects(chain, big, ref number, new Small { B = 1, S = 2 }, new[] { 5, 6, 7 }));
        Console.WriteLine(Closure(4));
        Console.WriteLine(new Box<string> { Item = "x" }.Show("y") + new Box<int> { Item = 1 }.Show(2));
        Console.WriteLine(Later(5).Result);
        Console.WriteLine(string.Join(",", Items(4)) + " " + number + " " + counter);
        return 100;
    }
}
