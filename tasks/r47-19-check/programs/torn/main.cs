using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading;
// Another thread writes 0 and -1 to a local of 8 bytes. An aligned read of 8 bytes has to see one of the two (ECMA-335 I.12.6.6).
unsafe class Torn
{
    static volatile bool s_stop;
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Start(long address, out Thread thread)
    {
        thread = new Thread(() =>
        {
            long* p = (long*)address;
            while (!s_stop) { for (int i = 0; i < 1000; i++) { Volatile.Write(ref *p, 0); Volatile.Write(ref *p, -1); } }
        });
        thread.Start();
    }
    [MethodImpl(MethodImplOptions.NoInlining)]
    static void Test(int count, Dictionary<string, int> seen)
    {
        long value = 0;
        Start((long)&value, out Thread thread);
        for (int i = 0; i < count; i++)
        {
            string s = Convert.ToString(value, 16); // a call of precompiled code with an operand of 8 and one of 4 bytes
            seen.TryGetValue(s, out int n);
            seen[s] = n + 1;
        }
        s_stop = true;
        thread.Join();
    }
    static int Main(string[] args)
    {
        var seen = new Dictionary<string, int>();
        Test(args.Length > 0 ? int.Parse(args[0]) : 200000, seen);
        int torn = 0;
        foreach (var p in seen) { bool ok = p.Key is "0" or "ffffffffffffffff"; if (!ok) torn += p.Value; Console.WriteLine($"{p.Key,-17} {p.Value}{(ok ? "" : "  TORN")}"); }
        Console.WriteLine(torn == 0 ? "OK" : $"{torn} torn reads");
        return torn == 0 ? 100 : 101;
    }
}
