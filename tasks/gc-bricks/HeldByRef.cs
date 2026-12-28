// HeldByRef.dll ROUNDS DEPTH: objects that only a byref keeps alive, all of them legal: to a field, into the middle of an array, one past the end of an array,
// to an element that holds a reference, into a string. Every stack frame holds some, with garbage between them, so that they lie in many regions. Then come collections
// of all generations and new objects in the freed memory, and every byref must still lead to its object. Returns 100, or 1 and says what is wrong.
using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;

sealed class Item { public long First; public object Other; public long Last; }

static class HeldByRef
{
    const MethodImplOptions NoInline = MethodImplOptions.NoInlining;
    static readonly Random s_random = new(7);
    static object s_sink;
    static object[] s_reuse;
    static int s_mode, s_checks;

    [MethodImpl(NoInline)] static ref long Field(long stamp) => ref new Item { First = ~stamp, Last = stamp }.Last;
    [MethodImpl(NoInline)] static Span<long> Middle(int length, long stamp) { long[] a = new long[length + 8]; Array.Fill(a, stamp); return a.AsSpan(length / 2, 8); }
    [MethodImpl(NoInline)] static Span<long> End(int length, long stamp) { long[] a = new long[length]; Array.Fill(a, stamp); return a.AsSpan(length); }
    [MethodImpl(NoInline)] static ref object Element(int length, long stamp) { object[] a = new object[length]; a[length / 3] = new Item { First = stamp }; return ref a[length / 3]; }
    [MethodImpl(NoInline)] static ref readonly char Text(int length, long stamp) => ref new string((char)('a' + stamp % 26), length).AsSpan()[length - 1];
    [MethodImpl(NoInline)] static void Garbage(int count) { for (int i = 0; i < count; i++) s_sink = new byte[1000]; }

    static int Size() => s_random.Next(20) switch { 0 => 11000 + s_random.Next(3000), < 5 => 1000 + s_random.Next(9000), < 12 => 100 + s_random.Next(900), _ => 1 + s_random.Next(60) };

    static void Check(bool good, string what, long stamp) { s_checks++; if (!good) { Console.WriteLine($"WRONG {what}, object {stamp}, mode {s_mode}"); Environment.Exit(1); } }

    static void Collect()
    {
        switch (s_mode)
        {
            case 0: GC.Collect(0, GCCollectionMode.Forced, true); break;
            case 1: GC.Collect(0, GCCollectionMode.Forced, true); GC.Collect(1, GCCollectionMode.Forced, true); break;
            case 2: GC.Collect(2, GCCollectionMode.Forced, true, true); break;
            case 3: GC.Collect(2, GCCollectionMode.Forced, true, false); break;
            case 4: GC.Collect(2, GCCollectionMode.Forced, false); break;
            case 5: GC.Collect(2, GCCollectionMode.Aggressive, true, true); break;
        }
        for (int i = 0; i < s_reuse.Length; i++) { var x = new long[40 + i % 300]; Array.Fill(x, 0x5b5b5b5b5b5b5b5b); s_reuse[i] = x; }
        GC.Collect(s_mode == 4 ? 1 : 0, GCCollectionMode.Forced, true);
    }

    [MethodImpl(NoInline)]
    static void Frame(int depth, long stamp)
    {
        ref long field = ref Field(stamp);
        Garbage(s_random.Next(40));
        Span<long> middle = Middle(Size(), stamp + 1), end = End(Size(), stamp + 2);
        Garbage(s_random.Next(200));
        ref object element = ref Element(Size(), stamp + 3);
        ref readonly char text = ref Text(Size(), stamp);

        if (depth > 1) Frame(depth - 1, stamp + 10); else Collect();

        Check(field == stamp && Unsafe.Subtract(ref field, 1) == ~stamp, "field", stamp);  // First and Last lie side by side
        foreach (long x in middle) Check(x == stamp + 1, "middle of an array", stamp);
        Check(end.Length == 0 && Unsafe.Subtract(ref MemoryMarshal.GetReference(end), 1) == stamp + 2, "end of an array", stamp);
        Check(element is Item { Other: null } item && item.First == stamp + 3, "element", stamp);
        Check(text == (char)('a' + stamp % 26), "string", stamp);
        element = new Item { First = stamp };  // a store through a byref into an object that may be old by now
        if (depth % 100 == 0) GC.Collect(0, GCCollectionMode.Forced, true);
        Check(((Item)element).First == stamp, "element after a store", stamp);
    }

    static int Main(string[] args)
    {
        int rounds = int.Parse(args[0]), depth = int.Parse(args[1]);
        s_reuse = new object[20000];
        for (int i = 0; i < rounds; i++) { s_mode = i % 6; Frame(depth, 1_000_000L * i); }
        Console.WriteLine($"HeldByRef OK {rounds} rounds, {s_checks} checks, collections {GC.CollectionCount(0)}/{GC.CollectionCount(1)}/{GC.CollectionCount(2)}");
        return 100;
    }
}
