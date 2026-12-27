/* Call boundary functions for callbounds. clang: see make-native.sh; cl: cl /nologo /O1 /LD /w cbnative.c */
/* no headers are needed, so that it can be compiled for any system */
typedef unsigned long long u64; typedef long long s64;
#if defined(_WIN32)
#define CBEXPORT __declspec(dllexport)
#else
#define CBEXPORT __attribute__((visibility("default")))
#endif
#if defined(_MSC_VER) && !defined(__clang__)
#define CB8 __declspec(align(8))
#else
#define CB8 _Alignas(8)
#endif
static u64 cbx(u64 h, u64 v) { h = (h ^ v) * 0x9E3779B97F4A7C15ULL; return h ^ (h >> 29); }
static u64 cbf(float f) { union { float f; unsigned int i; } u; u.f = f; return u.i; }
static u64 cbd(double f) { union { double f; u64 i; } u; u.f = f; return u.i; }
