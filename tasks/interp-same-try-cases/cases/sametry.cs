using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;

// Exceptions that leave a catch of a try with several handlers, with a nested try in different places
static class P
{
    const MethodImplOptions No = MethodImplOptions.NoInlining;
    static string s; static int z;
    [MethodImpl(No)] static void T() => throw new InvalidOperationException();
    [MethodImpl(No)] static void U() => throw new ArgumentException();
    [MethodImpl(No)] static void N() { }
    [MethodImpl(No)] static void L(string x) => s += x + " ";
    [MethodImpl(No)] static bool F(bool r) { L("filter"); return r; }
    // No nested try, as a control
    [MethodImpl(No)] static void A1() { try { T(); } catch (InvalidOperationException) { L("first"); U(); } catch (Exception) { L("WRONG"); } }
    [MethodImpl(No)] static void A2() { try { T(); } catch (InvalidOperationException) { L("first"); U(); } catch (Exception) { L("WRONG"); try { N(); } finally { L("nested"); } } }
    [MethodImpl(No)] static void A3() { try { T(); } catch (InvalidOperationException) { L("first"); throw; } catch (Exception) { L("WRONG"); try { N(); } catch (FormatException) { } } }
    [MethodImpl(No)] static void A4() { try { T(); } catch (InvalidOperationException) { L("first"); throw new Exception("x"); } catch (Exception) { L("WRONG"); foreach (var x in new List<int> { 1 }) N(); IEnumerable<int> e = new[] { 1 }; foreach (var x in e) N(); } }
    [MethodImpl(No)] static void A5() { try { T(); } catch (InvalidOperationException) { L("first"); z = 1 / z; } catch (Exception) { L("WRONG"); lock (s) N(); } }
    [MethodImpl(No)] static void A6() { try { T(); } catch (InvalidOperationException) { L("first"); try { U(); } finally { L("own"); } } catch (Exception) { L("WRONG"); } }
    [MethodImpl(No)] static void A7() { try { T(); } catch (InvalidOperationException) { L("first"); try { U(); } finally { L("own"); } } catch (Exception) { L("WRONG"); try { N(); } finally { L("nested"); } } }
    [MethodImpl(No)] static void A8() { try { T(); } catch (InvalidOperationException) when (F(true)) { L("first"); U(); } catch (Exception) when (F(true)) { L("WRONG"); try { N(); } finally { L("nested"); } } }
    [MethodImpl(No)] static void A9() { try { T(); } catch (FormatException) { L("no"); try { N(); } finally { L("nested"); } } catch (InvalidOperationException) { L("second"); U(); } catch (Exception) { L("WRONG"); try { N(); } finally { L("nested"); } } }
    [MethodImpl(No)] static void B1() { try { T(); } catch (FormatException) { L("no"); } catch (InvalidOperationException) { L("second"); try { N(); } finally { L("own"); } U(); } catch (ArgumentException) { L("WRONG"); } catch (Exception) { L("WRONG2"); } }
    [MethodImpl(No)] static void B2() { try { try { T(); } catch (InvalidOperationException) { L("first"); U(); } catch (Exception) { L("WRONG"); try { N(); } finally { L("nested"); } } finally { L("finally"); } } catch (Exception) { L("outer"); } }
    [MethodImpl(No)] static void B3() { try { T(); } catch (InvalidOperationException) { L("first"); try { try { U(); } catch (ArgumentException) { L("inner"); T(); } catch (Exception) { L("WRONG"); try { N(); } finally { } } } finally { L("own"); } } catch (Exception) { L("WRONG2"); try { N(); } finally { L("nested"); } } }
    // The later catch has to get the exceptions of the try itself, and its nested try has to work
    [MethodImpl(No)] static void C1() { try { U(); } catch (InvalidOperationException) { L("WRONG"); U(); } catch (Exception) { L("second"); try { T(); } catch (InvalidOperationException) { L("nested"); } finally { L("finally"); } } }
    [MethodImpl(No)] static void C2() { try { U(); } catch (InvalidOperationException) { L("WRONG"); } catch (Exception) { L("second"); try { try { T(); } finally { L("finally"); } } catch (InvalidOperationException) { L("nested"); T(); } catch (Exception) { L("WRONG2"); try { N(); } finally { } } } }
    // Two separate tries in one method, and a loop
    [MethodImpl(No)] static void C3() { for (int i = 0; i < 2; i++) { try { try { T(); } catch (InvalidOperationException) { L("first"); U(); } catch (Exception) { L("WRONG"); try { N(); } finally { } } } catch (ArgumentException) { L("outer"); } try { U(); } catch (InvalidOperationException) { L("WRONG"); try { N(); } finally { } } catch (ArgumentException) { L("right"); } } }
    [MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.Synchronized)] static void C4() { try { T(); } catch (InvalidOperationException) { L("first"); U(); } catch (Exception) { L("WRONG"); try { N(); } finally { L("nested"); } } }
    static async Task C5() { try { await Task.Yield(); T(); } catch (InvalidOperationException) { L("first"); U(); } catch (Exception) { L("WRONG"); try { N(); } finally { L("nested"); } } }
    // The example of dotnet/runtime issue 101772
    [MethodImpl(No)] static void C6() { try { throw new NotSupportedException(); } catch (NotSupportedException) { L("first"); throw new Exception("x"); } catch (InvalidOperationException) { L("WRONG"); try { N(); } finally { N(); } } catch (Exception) { L("WRONG2"); } finally { L("finally"); } }
    static void R(string n, Action a) { s = ""; z = 0; try { a(); L("returned"); } catch (Exception e) { L(e.GetType().Name); } Console.WriteLine($"{n} {s}"); }
    static void Main()
    {
        for (int i = 0; i < 2; i++)
        {
            R("A1", A1); R("A2", A2); R("A3", A3); R("A4", A4); R("A5", A5); R("A6", A6); R("A7", A7); R("A8", A8); R("A9", A9); R("B1", B1); R("B2", B2); R("B3", B3);
            R("C1", C1); R("C2", C2); R("C3", C3); R("C4", C4); R("C5", () => C5().GetAwaiter().GetResult()); R("C6", C6);
        }
    }
}
