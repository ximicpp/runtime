#include <errno.h>
#ifdef _WIN32
#include <windows.h>
#define EXPORT __declspec(dllexport)
#define NOINLINE __declspec(noinline)
#define THREAD(name) static DWORD WINAPI name(void* p)
typedef HANDLE thr; static void start(thr* h, LPTHREAD_START_ROUTINE f, void* p) { *h = CreateThread(0, 0, f, p, 0, 0); } static void join(thr h) { WaitForSingleObject(h, INFINITE); CloseHandle(h); }
#else
#include <pthread.h>
#define EXPORT
#define NOINLINE __attribute__((noinline))
#define THREAD(name) static void* name(void* p)
typedef pthread_t thr; static void start(thr* h, void* (*f)(void*), void* p) { pthread_create(h, 0, f, p); } static void join(thr h) { pthread_join(h, 0); }
#endif
typedef int (*cb)(int); EXPORT int through(cb f, int a) { return f(a); } NOINLINE static int rec(cb f, int a, int d) { volatile char b[200]; b[d] = 1; return d ? rec(f, a, d - 1) + b[d] - 1 : f(a); } EXPORT int deep(cb f, int a) { return rec(f, a, 50); }
EXPORT int seterr(cb f, int a) { errno = 1; return f(a); }
struct t { cb f; int n; long s; }; THREAD(run) { struct t* t = p; for (int i = 0; i < t->n; i++) t->s += t->f(i); return 0; }
EXPORT int many(cb f, int threads, int times) { thr h[16]; struct t t[16]; long s = 0; for (int i = 0; i < threads; i++) { t[i].f = f; t[i].n = times; t[i].s = 0; start(&h[i], run, &t[i]); } for (int i = 0; i < threads; i++) { join(h[i]); s += t[i].s; } return (int)s; }
