#include <stdint.h>
#include <string.h>
#include <errno.h>
#ifdef _MSC_VER
#define X __declspec(dllexport)
#else
#define X __attribute__((visibility("default")))
#endif
typedef struct { int32_t a, b; } S8; typedef struct { int64_t a, b; } S16; typedef struct { double x, y; } D2; typedef struct { float x, y, z; } F3; typedef struct { int64_t a, b, c; } S24; typedef struct { int32_t i; double d; } M16; typedef struct { uint8_t b; } B1; typedef struct { uint8_t b[3]; } B3; typedef struct { float f[4]; } F4;
X int32_t n_add(int32_t a, int32_t b) { return a + b; }
X int64_t n_mix(int8_t a, uint8_t b, int16_t c, uint16_t d, int32_t e, uint32_t f, int64_t g, uint64_t h, float i, double j, int8_t k, int64_t l) { return a * 3 + b * 5 + c * 7 + d * 11 + e * 13LL + f * 17LL + g * 19 + h * 23 + (int64_t)(i * 29) + (int64_t)(j * 31) + k * 37 + l * 41; }
/* small results with garbage in the rest of the register */
X int64_t n_i1(int64_t v) { return v; } X int64_t n_u1(int64_t v) { return v; } X int64_t n_i2(int64_t v) { return v; } X int64_t n_u2(int64_t v) { return v; }
X float n_f(float a, float b) { return a / b; } X double n_d(double a, double b) { return a / b; } X double n_many(double a, double b, double c, double d, double e, double f, double g, double h, double i, float j) { return a + 2 * b + 3 * c + 4 * d + 5 * e + 6 * f + 7 * g + 8 * h + 9 * i + 10 * j; }
X S8 n_s8(int32_t a) { S8 s = {a, -a}; return s; } X S16 n_s16(int64_t a) { S16 s = {a, a * 3}; return s; } X D2 n_d2(double a) { D2 s = {a, a / 3}; return s; } X F3 n_f3(float a) { F3 s = {a, a + 1, a + 2}; return s; }
X S24 n_s24(int64_t a, S24 b) { S24 s = {a + b.a, a - b.b, a ^ b.c}; return s; } X M16 n_m16(int32_t a, M16 b) { M16 s = {a + b.i, a * b.d}; return s; } X B1 n_b1(B1 b) { B1 s = {(uint8_t)(b.b + 200)}; return s; } X B3 n_b3(B3 b) { B3 s = {{b.b[2], b.b[0], b.b[1]}}; return s; } X F4 n_f4(F4 a, float b) { F4 s = {{a.f[3] * b, a.f[2], a.f[1], a.f[0]}}; return s; }
X int64_t n_sum(S8 a, S16 b, D2 c, F3 d, S24 e, M16 f, B1 g, B3 h) { return a.a + a.b * 2 + b.a * 3 + b.b * 4 + (int64_t)(c.x * 5 + c.y * 6 + d.x * 7 + d.y * 8 + d.z * 9) + e.a * 10 + e.b * 11 + e.c * 12 + f.i * 13 + (int64_t)(f.d * 14) + g.b * 15 + h.b[0] * 16 + h.b[1] * 17 + h.b[2] * 18; }
X void n_fill(int32_t *p, int32_t n, int32_t v) { for (int i = 0; i < n; i++) p[i] = v + i; }
X int32_t n_len(const char *s) { return s ? (int)strlen(s) : -1; } X int32_t n_wlen(const uint16_t *s) { int n = 0; while (s[n]) n++; return n; }
X int32_t n_err(int32_t e) { errno = e; return e + 1; } X int32_t n_bool(int32_t b) { return b ? 0x100 : 0; } X uint8_t n_ubool(int32_t b) { return b ? 7 : 0; }
typedef int32_t (*cb)(int32_t); X int32_t n_call(cb f, int32_t n) { int32_t r = 0; for (int i = 0; i < n; i++) r = r * 7 + f(i); return r; }
typedef S24 (*cbs)(S16, float); X S24 n_calls(cbs f, S16 a) { return f(a, 1.5f); }
X void n_void(void) {} static int32_t cnt; X int32_t n_count(void) { return ++cnt; }
