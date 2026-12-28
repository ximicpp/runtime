using System;
using System.Runtime;
using System.Runtime.InteropServices;
using System.Threading;

// GcCheck SECONDS SEED THREADS: random object graph under random collections. Every reference keeps the stamp of its target
// beside it, every byte array is a function of its owner's stamp, so a lost, moved or overwritten object is noticed.
// Prints "GcCheck OK ..." and returns 100, or says what is wrong and returns 1.
sealed class Node { public long Stamp, StampA, StampB; public Node A, B; public byte[] Data; public Node[] Many; public long[] ManyStamps; public int Depth; }

sealed class World
{
    readonly Random _r; readonly Node[] _all; readonly long[] _stamps; readonly Node[][] _big; readonly long[][] _bigStamps;
    readonly GCHandle[] _pins = new GCHandle[64]; readonly byte[][] _pinned = new byte[64][]; readonly WeakReference<Node>[] _weak = new WeakReference<Node>[256]; readonly long[] _weakStamps = new long[256];
    long _next; public long Steps, Checks;

    public World(int seed, int size)
    {
        _r = new Random(seed); _next = (long)seed << 40; _all = new Node[size]; _stamps = new long[size]; _big = new Node[24][]; _bigStamps = new long[24][];
        for (int i = 0; i < size; i++) Put(_all, _stamps, i, Make());
        for (int i = 0; i < _big.Length; i++) { int n = i < 12 ? 100 + _r.Next(900) : i < 20 ? 7000 + _r.Next(3600) : 11000 + _r.Next(60000); _big[i] = new Node[n]; _bigStamps[i] = new long[n]; }
    }

    static void Put(Node[] to, long[] stamps, int i, Node n) { to[i] = n; stamps[i] = n is null ? 0 : n.Stamp; }
    static byte Expected(long stamp, int i) => (byte)(stamp * 31 + i * 7);

    int Size() { int k = _r.Next(1000); return k < 700 ? _r.Next(64) : k < 950 ? _r.Next(1000) : k < 998 ? _r.Next(9000) : 85000 + _r.Next(100000); }

    Node Old() { Node n = _all[_r.Next(_all.Length)]; return n is null || n.Depth > 6 ? null : n; }

    Node Make()
    {
        var n = new Node { Stamp = ++_next, Data = new byte[Size()] };
        for (int i = 0; i < n.Data.Length; i++) n.Data[i] = Expected(n.Stamp, i);
        n.A = Old(); n.StampA = n.A is null ? 0 : n.A.Stamp; n.B = Old(); n.StampB = n.B is null ? 0 : n.B.Stamp;
        n.Depth = 1 + Math.Max(n.A is null ? 0 : n.A.Depth, n.B is null ? 0 : n.B.Depth);
        if (_r.Next(8) == 0) { int c = _r.Next(200); n.Many = new Node[c]; n.ManyStamps = new long[c]; }
        return n;
    }

    static void Fail(string s) { Console.WriteLine("GcCheck WRONG: " + s); Environment.Exit(1); }

    void Check(Node n, long stamp, int depth)
    {
        if (n is null) { if (stamp != 0) Fail("lost " + stamp); return; }
        Checks++;
        if (n.Stamp != stamp) Fail($"stamp {n.Stamp}, expected {stamp}");
        byte[] d = n.Data; int step = Math.Max(1, d.Length / 50); for (int i = 0; i < d.Length; i += step) if (d[i] != Expected(stamp, i)) Fail($"byte {i} of {stamp}");
        if (depth == 0) return;
        Check(n.A, n.StampA, depth - 1); Check(n.B, n.StampB, depth - 1);
        if (n.Many is Node[] m) for (int i = 0; i < m.Length; i++) Check(m[i], n.ManyStamps[i], 0);
    }

    // the only thing that keeps the array alive is a pointer into its middle
    long Interior(int n)
    {
        long stamp = ++_next; Span<long> s = new long[n + 8].AsSpan(n / 2, 8); for (int i = 0; i < 8; i++) s[i] = stamp + i;
        ref long mid = ref s[3]; for (int k = 0; k < 40; k++) Make(); if (_r.Next(20) == 0) GC.Collect(_r.Next(2));
        for (int i = 0; i < 8; i++) if (s[i] != stamp + i) Fail("interior span " + i); if (mid != stamp + 3) Fail("interior ref");
        return mid;
    }

    public void Step()
    {
        Steps++; int stores = _r.Next(4) switch { 0 => 1, 1 => 10, 2 => 100, _ => 1000 };
        for (int k = 0; k < stores; k++)
        {
            int w = _r.Next(10);
            if (w < 6) Put(_all, _stamps, _r.Next(_all.Length), Make());
            else if (w < 9) { int b = _r.Next(_big.Length); Put(_big[b], _bigStamps[b], _r.Next(_big[b].Length), _r.Next(5) == 0 ? null : Make()); }
            else { Node o = _all[_r.Next(_all.Length)]; if (o.Many is { Length: > 0 } m) { Node x = Make(); x.A = x.B = null; x.StampA = x.StampB = 0; Put(m, o.ManyStamps, _r.Next(m.Length), x); } }
        }
        for (int k = _r.Next(3000); k > 0; k--) Make();
        int p = _r.Next(_pins.Length); if (_pins[p].IsAllocated) { byte[] a = _pinned[p]; if (Marshal.UnsafeAddrOfPinnedArrayElement(a, 0) != _pins[p].AddrOfPinnedObject()) Fail("pinned object moved"); for (int i = 0; i < a.Length; i++) if (a[i] != Expected(p, i)) Fail("pinned bytes"); _pins[p].Free(); }
        byte[] q = new byte[1 + _r.Next(3000)]; for (int i = 0; i < q.Length; i++) q[i] = Expected(p, i); _pinned[p] = q; _pins[p] = GCHandle.Alloc(q, GCHandleType.Pinned);
        int e = _r.Next(_weak.Length); if (_weak[e] is { } wr && wr.TryGetTarget(out Node t) && t.Stamp != _weakStamps[e]) Fail("weak reference"); int f = _r.Next(_all.Length); _weak[e] = new WeakReference<Node>(_all[f]); _weakStamps[e] = _stamps[f];
        Interior(1 + _r.Next(5000));
        switch (_r.Next(60))
        {
            case 0: GC.Collect(2, GCCollectionMode.Forced, true, true); break;
            case 1: GC.Collect(2, GCCollectionMode.Forced, true, false); break;
            case 2: case 3: case 4: GC.Collect(2, GCCollectionMode.Forced, false); break;
            case 5: GCSettings.LargeObjectHeapCompactionMode = GCLargeObjectHeapCompactionMode.CompactOnce; GC.Collect(); break;
            case 6: GC.Collect(2, GCCollectionMode.Aggressive, true, true); break;
            case 7: case 8: case 9: GC.Collect(1); break;
            case 10: case 11: case 12: GC.Collect(0); break;
        }
        for (int k = 0; k < 50; k++) { int i = _r.Next(_all.Length); Check(_all[i], _stamps[i], 3); }
        int g = _r.Next(_big.Length); for (int i = 0; i < _big[g].Length; i++) Check(_big[g][i], _bigStamps[g][i], 0);
    }

    public void CheckAll() { for (int i = 0; i < _all.Length; i++) Check(_all[i], _stamps[i], 2); for (int g = 0; g < _big.Length; g++) for (int i = 0; i < _big[g].Length; i++) Check(_big[g][i], _bigStamps[g][i], 1); }
}

static class GcCheck
{
    static int Main(string[] a)
    {
        double seconds = double.Parse(a[0]); int seed = int.Parse(a[1]), threads = int.Parse(a[2]); long steps = 0, checks = 0; var t = new Thread[threads]; long end = Environment.TickCount64 + (long)(seconds * 1000);
        for (int k = 0; k < threads; k++) { int n = k; t[k] = new Thread(() => { var w = new World(seed * 100 + n + 1, 4000); while (Environment.TickCount64 < end) w.Step(); w.CheckAll(); Interlocked.Add(ref steps, w.Steps); Interlocked.Add(ref checks, w.Checks); }); t[k].Start(); }
        foreach (Thread x in t) x.Join();
        Console.WriteLine($"GcCheck OK {steps} steps, {checks} objects checked, collections {GC.CollectionCount(0)}/{GC.CollectionCount(1)}/{GC.CollectionCount(2)}, server {GCSettings.IsServerGC}"); return 100;
    }
}
