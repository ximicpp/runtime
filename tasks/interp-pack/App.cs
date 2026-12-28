// Loops, strings, collections, generics, exceptions and tasks: enough work that methods get hot
using System; using System.Collections.Generic; using System.Linq; using System.Text; using System.Threading.Tasks;
static class App
{
    static int Primes(int n) { int count = 0; for (int i = 2; i < n; i++) { bool prime = true; for (int k = 2; k * k <= i; k++) if (i % k == 0) { prime = false; break; } if (prime) count++; } return count; }
    static ulong Mix(ulong x) { x ^= x >> 33; x *= 0xff51afd7ed558ccd; x ^= x >> 29; return x; }
    static double Sum(double[] a) { double s = 0; foreach (double d in a) s += Math.Sqrt(d); return s; }
    static int Caught(int n) { int c = 0; for (int i = 0; i < n; i++) try { if (i % 3 == 0) throw new InvalidOperationException(); c++; } catch (InvalidOperationException) { c += 2; } finally { c++; } return c; }
    static async Task<int> Later(int n) { int s = 0; for (int i = 0; i < n; i++) { await Task.Yield(); s += i; } return s; }
    static int Main()
    {
        ulong h = 1; for (int i = 0; i < 300000; i++) h = Mix(h + (ulong)i);
        var words = new Dictionary<string, int>(); for (int i = 0; i < 20000; i++) { string k = "w" + i % 97; words[k] = words.GetValueOrDefault(k) + i; }
        var text = new StringBuilder(); foreach (var p in words.OrderBy(p => p.Key, StringComparer.Ordinal).Take(5)) text.Append(p.Key).Append('=').Append(p.Value).Append(' ');
        Console.WriteLine($"{Primes(30000)} {h:x} {Sum(Enumerable.Range(0, 50000).Select(i => (double)i).ToArray()):F3} {Caught(300)} {Later(500).GetAwaiter().GetResult()} {text}");
        Console.WriteLine(typeof(App).Assembly.GetName().Name + " " + Environment.Version);
        return 100;
    }
}
