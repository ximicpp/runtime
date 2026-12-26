using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
unsafe class So
{
    class Box { public int V; }
    static int s; static Box Null; static int* Bad = (int*)8;
    [MethodImpl(MethodImplOptions.NoInlining)] static int Plain(int n) { s = n; return Plain(n + 1) + 1; }
    // Each level handles a null reference
    [MethodImpl(MethodImplOptions.NoInlining)] static int InCatch(int n) { s = n; try { return Null.V; } catch (NullReferenceException) { return InCatch(n + 1) + 1; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int InFilter(int n) { s = n; try { return Null.V; } catch (NullReferenceException) when (InFilter(n + 1) == 0) { return 1; } }
    [MethodImpl(MethodImplOptions.NoInlining)] static int InFinally(int n) { s = n; try { try { return Null.V; } finally { InFinally(n + 1); } } catch (NullReferenceException) { return 1; } }
    // The exception happens with little stack left
    [MethodImpl(MethodImplOptions.NoInlining)] static int Near(int n, int max, bool div) { if (n == max) { try { return div ? 1 / s0 : Null.V; } catch (Exception e) when (e is NullReferenceException or DivideByZeroException) { return -1; } } return Near(n + 1, max, div) + 1; }
    static int s0;
    static int Main(string[] a)
    {
        string mode = a[0]; int size = a.Length > 1 ? int.Parse(a[1]) : 0;
        int r = 0;
        void Run()
        {
            switch (mode)
            {
                case "plain": Plain(0); break;
                case "catch": InCatch(0); break;
                case "filter": InFilter(0); break;
                case "finally": InFinally(0); break;
                case "near": r = Near(0, int.Parse(a[2]), false); break;
            }
        }
        if (size == 0) Run(); else { var t = new Thread(Run, size); t.Start(); t.Join(); }
        Console.WriteLine("done " + r); return 100;
    }
}
