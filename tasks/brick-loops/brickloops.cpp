// Times the loops over the brick table that a generation 0 collection runs, in the forms of main and of number 105.
// cl /O2 /Oi /Gy /GS brickloops.cpp        clang++ -O2 -fno-strict-aliasing brickloops.cpp
// The table is a static member that every store may change as far as the compiler knows, as in gc_heap.
#include <chrono>
#include <cstdint>
#include <cstdio>
#include <cstring>
#include <algorithm>
#include <vector>
#ifdef _MSC_VER
#define NOINLINE __declspec(noinline)
#else
#define NOINLINE __attribute__((noinline))
#endif

struct gc_heap
{
    static short* brick_table;
    static size_t found;
    static NOINLINE void plug (size_t b);
    static inline void set_brick (size_t index, ptrdiff_t val)
    {
        if (val < -32767) val = -32767;
        if (val >= 0) brick_table[index] = (short)val + 1; else brick_table[index] = (short)val;
    }
    static inline size_t skip16 (size_t brick, size_t end_brick);
    static inline size_t skip4 (size_t brick, size_t end_brick);
    static NOINLINE void gap_loop (size_t start, size_t end);
    static NOINLINE void gap_memset (size_t start, size_t end);
    static NOINLINE void minus_one_loop (size_t start, size_t end);
    static NOINLINE void walk_loop (size_t start, size_t end);
    static NOINLINE void walk_skip16 (size_t start, size_t end);
    static NOINLINE void walk_skip4 (size_t start, size_t end);
    static NOINLINE void clear (size_t start, size_t end);
};
short* gc_heap::brick_table; size_t gc_heap::found;
void gc_heap::plug (size_t b) { found += b; }

// main, plan phase: the gap before a pinned plug
void gc_heap::gap_loop (size_t start, size_t end) { size_t b = start + 1; while (b < end) { set_brick (b, start - b); b++; } }
// new form
void gc_heap::gap_memset (size_t start, size_t end) { size_t last = end - 1; if (last != start) { memset (&brick_table[start + 1], 0xff, (last - start) * sizeof (brick_table[0])); set_brick (last, start - last); } }
// main, plan phase: bricks behind the last plug
void gc_heap::minus_one_loop (size_t start, size_t end) { size_t b = start + 1; while (b < end) { set_brick (b, -1); b++; } }
// main, relocate and compact phase
void gc_heap::walk_loop (size_t b, size_t end) { while (b <= end) { int e = brick_table[b]; if (e >= 0) plug (b); b++; } }
// new form
size_t gc_heap::skip16 (size_t brick, size_t end_brick)
{
    uint64_t entries[4]; const size_t count = 16; const uint64_t sign_bits = 0x8000800080008000;
    while ((brick + count) <= (end_brick + 1))
    {
        memcpy (entries, &brick_table[brick], sizeof (entries));
        if ((entries[0] & entries[1] & entries[2] & entries[3] & sign_bits) != sign_bits) break;
        brick += count;
    }
    return brick;
}
void gc_heap::walk_skip16 (size_t b, size_t end) { while (b <= end) { int e = brick_table[b]; if (e >= 0) plug (b); b = skip16 (b + 1, end); } }
// 4 at a time with one local variable
size_t gc_heap::skip4 (size_t brick, size_t end_brick)
{
    const uint64_t sign_bits = 0x8000800080008000; const short* table = brick_table;
    while ((brick + 4) <= (end_brick + 1))
    {
        uint64_t entries; memcpy (&entries, &table[brick], sizeof (entries));
        if ((entries & sign_bits) != sign_bits) break;
        brick += 4;
    }
    return brick;
}
void gc_heap::walk_skip4 (size_t b, size_t end) { while (b <= end) { int e = brick_table[b]; if (e >= 0) plug (b); b = skip4 (b + 1, end); } }
void gc_heap::clear (size_t start, size_t end) { memset (&brick_table[start], 0, (end - start) * sizeof (brick_table[0])); }

int main ()
{
    const size_t max = 131072; std::vector<short> table (max + 64), other (8 << 20); gc_heap::brick_table = table.data ();
    struct { const char* name; void (*f)(size_t, size_t); bool walk; } forms[] = {
        { "gap before a pinned plug, main", gc_heap::gap_loop, false }, { "the same, new", gc_heap::gap_memset, false }, { "bricks behind a plug, main", gc_heap::minus_one_loop, false },
        { "relocate/compact walk, main", gc_heap::walk_loop, true }, { "the same, new (16)", gc_heap::walk_skip16, true }, { "the same, 4 at a time", gc_heap::walk_skip4, true }, { "clear bricks of freed regions", gc_heap::clear, false } };
    printf ("us for all bricks of 32 MB, 64 parts, median of 301; 4096 = 8,192 bricks, 1024 = 32,768; cold = 16 MB of other memory written before\n%-34s %10s %10s %10s %10s\n", "", "4096", "1024", "4096 cold", "1024 cold");
    for (auto& f : forms)
    {
        printf ("%-34s", f.name);
        for (int cold = 0; cold < 2; cold++) for (size_t n : { (size_t)8192, (size_t)32768 })
        {
            std::vector<double> t;
            for (int r = 0; r < (cold ? 61 : 301); r++)
            {
                if (f.walk) { memset (table.data (), 0xff, n * 2); for (int p = 0; p < 64; p++) table[p * (n / 64)] = 5; }
                if (cold) for (size_t i = 0; i < other.size (); i += 16) other[i]++;
                auto a = std::chrono::steady_clock::now ();
                for (int p = 0; p < 64; p++) f.f (p * (n / 64), f.walk ? (p + 1) * (n / 64) - 1 : (p + 1) * (n / 64));
                t.push_back (std::chrono::duration<double, std::micro> (std::chrono::steady_clock::now () - a).count ());
            }
            std::sort (t.begin (), t.end ()); printf (" %10.2f", t[t.size () / 2]);
        }
        printf ("\n");
    }
    printf ("%zu\n", gc_heap::found); return 0;
}
