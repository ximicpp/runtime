#include <cstdio>
#include <cstdint>
#include <cstring>
#include <unwind.h>
// Stubs behind the helpers: every one throws. The caller keeps six values in callee-saved registers over the call.
static int frames; static _Unwind_Reason_Code cb(_Unwind_Context*, void*) { frames++; return _URC_NO_REASON; }
extern "C" {
void* RhpGcAlloc(void*, uint32_t, intptr_t, void*) { frames = 0; _Unwind_Backtrace(cb, nullptr); throw 42; }
void* RhpGcAllocMaybeFrozen(void*, intptr_t, void*) { throw 42; }
void RhExceptionHandling_FailedAllocation_Helper(void*, uintptr_t, void*) { throw 42; }
thread_local char t_runtime_thread_locals[4096];
void* RhpNewObject(void*, uint32_t); void* RhpNewVariableSizeObject(void*, intptr_t); void* RhpNewMaybeFrozen(void*); void* RhpNewArrayMaybeFrozen(void*, intptr_t); void* RhExceptionHandling_FailedAllocation(void*, uintptr_t);
}
volatile uint64_t in[6] = {0x1111, 0x2222, 0x3333, 0x4444, 0x5555, 0x6666};
template<class F> __attribute__((noinline)) int run(F f)
{
    uint64_t a = in[0], b = in[1], c = in[2], d = in[3], e = in[4], g = in[5]; int caught = 0;
    asm volatile("" : "+r"(a), "+r"(b), "+r"(c), "+r"(d), "+r"(e), "+r"(g));
    try { f(); } catch (int x) { caught = x; }
    asm volatile("" : "+r"(a), "+r"(b), "+r"(c), "+r"(d), "+r"(e));
    return (caught == 42 ? 0 : 1000) + (a != in[0]) + (b != in[1]) + (c != in[2]) + (d != in[3]) + (e != in[4]) + (g != in[5]);
}
#define T(x) { int r = run([]{ asm volatile("" ::: "memory"); x; }); printf("%-60s wrong registers: %d\n", #x, r); bad += r; }
int main() { int bad = 0;
    T(RhpNewObject((void*)0xdead0000, 0)); T(RhpNewVariableSizeObject((void*)0xdead0000, 5)); T(RhpNewMaybeFrozen((void*)0xdead0000)); T(RhpNewArrayMaybeFrozen((void*)0xdead0000, 5)); T(RhExceptionHandling_FailedAllocation((void*)0xdead0000, 0));
    printf("frames in the backtrace %d\n", frames); return bad; }
