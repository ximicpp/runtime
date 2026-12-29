// What a call through the functions for the shapes costs with MSVC, without the runtime: a small interpreter calls machine code.
#include <windows.h>
#include <intrin.h>
#include <stdint.h>
#include <stdio.h>
#include <string.h>
#include <type_traits>
#include <utility>
#ifndef HOST_AMD64
#define HOST_AMD64 1
#endif
#ifndef HOST_WINDOWS
#define HOST_WINDOWS 1
#endif
#define LIKELY(x) (x)
#define LIMITED_METHOD_CONTRACT
#ifdef _MSC_VER
#define NOCF __declspec(guard(nocf))
#else
#define NOCF
#endif
#define NOINL __declspec(noinline)
typedef uintptr_t PCODE;
typedef void (*InterpShapeCaller)(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result);
#include "interpcallshapes.inl"

enum { INC, STORE, LOOP, HELPER, SHAPE, SHAPE2, INLINE, NOTHING, ADD, SUB, MOVE, CLEAR, EXIT };
struct Data { PCODE target; InterpShapeCaller caller; };
static int64_t g_result;

// Like the executor: one jump for all instructions, pFrame->ip is written before a call
NOINL static void Execute(const int32_t* code, int8_t* stack, Data* data, const int32_t* volatile* frameIp, int64_t n)
{
    const int32_t* ip = code;
    int64_t left = n;
    for (;;)
    {
        switch (ip[0])
        {
            case INC: *(int32_t*)(stack + ip[1]) += 1; ip += 2; break;
            case ADD: *(int32_t*)(stack + ip[1]) = *(int32_t*)(stack + ip[2]) + *(int32_t*)(stack + ip[3]); ip += 4; break;
            case SUB: *(int32_t*)(stack + ip[1]) = *(int32_t*)(stack + ip[2]) - *(int32_t*)(stack + ip[3]); ip += 4; break;
            case MOVE: *(int64_t*)(stack + ip[1]) = *(int64_t*)(stack + ip[2]); ip += 3; break;
            case CLEAR: *(int64_t*)(stack + ip[1]) = 0; ip += 2; break;
            case STORE: g_result = *(int64_t*)(stack + ip[1]); ip += 2; break;
            case LOOP: ip = (--left > 0) ? code : ip + 1; break;
            case HELPER: // J_HELPER_2
            {
                const int32_t* start = ip;
                *frameIp = ip + 4;
                int64_t result = ((int64_t (*)(int64_t, int64_t))data->target)(*(int64_t*)(stack + start[2]), *(int64_t*)(stack + start[3]));
                *(int64_t*)(stack + start[1]) = result;
                ip = start + 4;
                break;
            }
            case SHAPE: // J_CALL_4 and J_CALL_8, through the table
            {
                const int32_t* operands = ip;
                ip += 12;
                *frameIp = ip;
                s_shapeCallers.callers[InterpCallShape::FunctionOf(operands[3])](data->target, operands + 3, stack, stack + operands[1]);
                break;
            }
            case SHAPE2: // through another function
            {
                const int32_t* operands = ip;
                ip += 12;
                *frameIp = ip;
                data->caller(data->target, operands + 3, stack, stack + operands[1]);
                break;
            }
            case INLINE: // The executor calls the target itself, with the types of this shape
            {
                const int32_t* start = ip;
                *frameIp = ip + 12;
                double result = ((double (*)(double, double))data->target)(*(double*)(stack + start[4]), *(double*)(stack + start[5]));
                *(double*)(stack + start[1]) = result;
                ip = start + 12;
                break;
            }
            case NOTHING: ip++; break;
            default: return;
        }
    }
}

// Two double by hand. MSVC's own types instead of (...), and without the check of Control Flow Guard for the target.
NOINL static void Hand(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result)
{
    *(double*)result = ((double (*)(double, double))target)(*(double*)(stack + operands[1]), *(double*)(stack + operands[2]));
}
NOCF NOINL static void HandNoCheck(PCODE target, const int32_t* operands, int8_t* stack, int8_t* result)
{
    *(double*)result = ((double (*)(double, double))target)(*(double*)(stack + operands[1]), *(double*)(stack + operands[2]));
}

static double g_loop;
static void Time(const char* name, int op, PCODE target, int ints, int floats, InterpCallShape::Result result, InterpShapeCaller caller = NULL)
{
    alignas(64) static int8_t stack[256];
    for (int i = 0; i < 16; i++) *(double*)(stack + 8 * i) = 1.5;
    int32_t code[32] = {}, k = 0;
    code[k++] = INC; code[k++] = 200;
    if (op == HELPER) { int32_t c[] = {HELPER, 128, 0, 8}; for (int32_t x : c) code[k++] = x; }
    else if (op != NOTHING)
    {
        InterpCallShape shape = {}; shape.ints = ints; shape.floats = floats; shape.result = result;
        code[k] = op; code[k + 1] = 128; code[k + 3] = shape.Encode();
        for (int i = 0; i < 8; i++) code[k + 4 + i] = 8 * i;
        k += 12;
    }
    code[k++] = STORE; code[k++] = 128; code[k++] = LOOP; code[k++] = EXIT;
    Data data = {target, caller}; const int32_t* volatile frameIp = code;
    LARGE_INTEGER f, a, b; QueryPerformanceFrequency(&f); double best = 1e9; const int64_t N = 1000000;
    for (int r = 0; r < 25; r++) { QueryPerformanceCounter(&a); Execute(code, stack, &data, &frameIp, N); QueryPerformanceCounter(&b); double t = (double)(b.QuadPart - a.QuadPart) * 1e9 / f.QuadPart / N; if (t < best) best = t; }
    if (op == NOTHING) g_loop = best;
    printf("%-58s%6.1f ns, %5.1f more than the loop\n", name, best, best - g_loop);
}
int main()
{
#ifdef _MSC_VER
    printf("hardware shadow stack of this process: %s\n", (_rdsspq() != 0) ? "on" : "off");
#endif
    // Machine code in memory of its own, like managed code
    uint8_t* m = (uint8_t*)VirtualAlloc(NULL, 4096, MEM_COMMIT | MEM_RESERVE, PAGE_EXECUTE_READWRITE);
    const uint8_t addInts[] = {0x48, 0x8D, 0x04, 0x11, 0xC3}, addDoubles[] = {0xF2, 0x0F, 0x58, 0xC1, 0xC3}, addDoublesAvx[] = {0xC5, 0xFB, 0x58, 0xC1, 0xC3}, buffer[] = {0x48, 0x89, 0xC8, 0x48, 0x89, 0x11, 0xC3};
    memcpy(m, addInts, sizeof(addInts)); memcpy(m + 64, addDoubles, sizeof(addDoubles)); memcpy(m + 128, buffer, sizeof(buffer)); memcpy(m + 192, addDoublesAvx, sizeof(addDoublesAvx));
    // The same behind jmp [address], at an address that isn't a multiple of 16, like the runtime's precode
    PCODE pre[3]; int at[] = {0, 64, 128};
    for (int i = 0; i < 3; i++) { uint8_t* p = m + 512 + 24 * i + 8; int32_t d = (int32_t)(m + 1024 + 8 * i - (p + 6)); p[0] = 0xFF; p[1] = 0x25; memcpy(p + 2, &d, 4); *(uint8_t**)(m + 1024 + 8 * i) = m + at[i]; pre[i] = (PCODE)p; }
    typedef InterpCallShape S; const PCODE ints = (PCODE)m, doubles = (PCODE)(m + 64), buf = (PCODE)(m + 128);
    Time("loop alone", NOTHING, 0, 0, 0, S::Int);
    Time("2 int, instruction with the types (J_HELPER)", HELPER, ints, 2, 0, S::Int);
    Time("2 int, function for the shape (J_CALL)", SHAPE, ints, 2, 0, S::Int);
    Time("2 double, function for the shape", SHAPE, doubles, 2, 2, S::Float);
    Time("2 double, callee with AVX instructions", SHAPE, (PCODE)(m + 192), 2, 2, S::Float);
    Time("2 double, one function by hand", SHAPE2, doubles, 2, 2, S::Float, Hand);
    Time("2 double, by hand, target not checked", SHAPE2, doubles, 2, 2, S::Float, HandNoCheck);
    Time("2 double, in the executor itself", INLINE, doubles, 2, 2, S::Float);
    Time("8 int, function for the shape", SHAPE, ints, 8, 0, S::Int);
    Time("8 double, function for the shape", SHAPE, doubles, 8, 8, S::Float);
    Time("1 int, result in a buffer", SHAPE, buf, 1, 0, S::Buffer0);
    Time("2 int, J_HELPER, through a precode", HELPER, pre[0], 2, 0, S::Int);
    Time("2 int, function for the shape, through a precode", SHAPE, pre[0], 2, 0, S::Int);
    Time("2 double, function for the shape, through a precode", SHAPE, pre[1], 2, 2, S::Float);
    return 0;
}
