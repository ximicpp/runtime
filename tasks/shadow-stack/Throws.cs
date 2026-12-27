// Throws without async methods. Throws <case>, 100 = right
using System; using System.Collections.Generic; using System.Runtime.CompilerServices; using System.Runtime.ExceptionServices; using System.Runtime.InteropServices;
static unsafe class Throws
{
    const MethodImplOptions NI = MethodImplOptions.NoInlining;
    static int count;
    [MethodImpl(NI)] static void Thr(int i) { if (i >= 0) throw new InvalidOperationException("m" + i); }
    [MethodImpl(NI)] static void Is(Exception e, int i) { if (e.Message != "m" + i) throw new Exception("wrong exception " + e.Message); count++; }
    [MethodImpl(NI)] static void Same(int i) { try { if (i >= 0) throw new InvalidOperationException("m" + i); } catch (InvalidOperationException e) { Is(e, i); } }
    [MethodImpl(NI)] static void Callee(int i) { try { Thr(i); } catch (InvalidOperationException e) { Is(e, i); } }
    [MethodImpl(NI)] static void Rethrow(int i) { try { try { Thr(i); } catch (InvalidOperationException) { throw; } } catch (Exception e) { Is(e, i); } }
    [MethodImpl(NI)] static void FromCatch(int i) { try { try { Thr(i); } catch (InvalidOperationException) { Thr(i + 1); } } catch (Exception e) { Is(e, i + 1); } }
    [MethodImpl(NI)] static void Finally(int i) { int x = 0; try { try { Thr(i); } finally { x = i; } } catch (Exception e) when (x == 0 || x == i) { Is(e, i); } if (x != i) throw new Exception("no finally"); }
    [MethodImpl(NI)] static void Filter(int i) { try { Thr(i); } catch (Exception e) when (e.Message.Length > 100) { count = -1000; } catch (Exception e) { Is(e, i); } }
    [MethodImpl(NI)] static Exception Caught(int i) { try { Thr(i); } catch (Exception e) { return e; } return null; }
    [MethodImpl(NI)] static void Captured(int i) { var info = ExceptionDispatchInfo.Capture(Caught(i)); try { info.Throw(); } catch (Exception e) { Is(e, i); } }
    [MethodImpl(NI)] static void Deep(int d, int i) { if (d == 0) Thr(i); else Deep(d - 1, i); count += 1000000; }
    [MethodImpl(NI)] static void Far(int i) { try { Deep(20, i); } catch (Exception e) { Is(e, i); } }
    [MethodImpl(NI)] static void Null(int i) { try { ((string)(i < 0 ? "" : null)).GetHashCode(); } catch (NullReferenceException) { count++; } }
    [MethodImpl(NI)] static void Compiled(int i) { try { new List<int> { 3, 2, 1 }.ForEach(x => Thr(i)); } catch (Exception e) { Is(e, i); } }
    [UnmanagedCallersOnly] static void Native(int i) { try { Thr(i); } catch (Exception e) { Is(e, i); } }
    [MethodImpl(NI)] static void Reverse(int i) { ((delegate* unmanaged<int, void>)&Native)(i); }
    static IEnumerable<int> Items(int i) { yield return 1; Thr(i); }
    [MethodImpl(NI)] static void Iterator(int i) { try { foreach (int x in Items(i)) { } } catch (Exception e) { Is(e, i); } }
    static int Main(string[] args)
    {
        Action<int> test = args[0] switch { "Same" => Same, "Callee" => Callee, "Rethrow" => Rethrow, "FromCatch" => FromCatch, "Finally" => Finally, "Filter" => Filter, "Captured" => Captured,
            "Far" => Far, "Null" => Null, "Compiled" => Compiled, "Reverse" => Reverse, "Iterator" => Iterator, _ => throw new ArgumentException(args[0]) };
        for (int i = 0; i < 200; i++) test(i);
        for (int i = 0; i < 3; i++) { System.Threading.Thread.Sleep(20); test(i); }
        Console.WriteLine($"{args[0]}: {count} of 203");
        return count == 203 ? 100 : 101;
    }
}
