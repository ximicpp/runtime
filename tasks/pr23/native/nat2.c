#include <stdint.h>
#include <stdlib.h>
#ifdef _MSC_VER
#define X __declspec(dllexport)
#else
#define X __attribute__((visibility("default")))
#endif
X int32_t ident(int32_t v) { return v; }
X int64_t ident64(int64_t v) { return v; }
X int64_t many(int32_t a, int32_t b, int32_t c, int32_t d, int32_t e, int32_t f, int32_t g, int32_t h) { return a + 3LL * b + 5LL * c + 7LL * d + 11LL * e + 13LL * f + 17LL * g + 19LL * h; }
X int32_t add(int32_t a, int32_t b) { return a * 1000 + b; }
X double fadd(float a, double b) { return a * 100 + b; }
X void* ptr(void* p, int32_t n) { return (char*)p + n; }
typedef int32_t (*cb)(int32_t); X int32_t callback(cb f, int32_t v) { return f(v) + 1; }
