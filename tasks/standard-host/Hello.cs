using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

static class Hello
{
    static async Task<int> Add(int a, int b)
    {
        await Task.Delay(1);
        return a + b;
    }

    static int Main()
    {
        var words = new Dictionary<string, int> { ["one"] = 1, ["two"] = 2, ["three"] = 3 };
        int sum = words.Where(w => w.Key.Length > 2).Sum(w => w.Value);
        try { throw new InvalidOperationException("caught"); }
        catch (InvalidOperationException e) { Console.WriteLine($"{e.Message} {Add(sum, 4).Result}"); }
        Console.WriteLine("Hello World " + Environment.Version);
        return 100;
    }
}
