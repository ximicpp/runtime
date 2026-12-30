/* Wait: tells another thread that native code runs, then waits until that thread has finished a garbage collection. That can't
   happen while the runtime believes that this thread runs managed code. 1: finished, 0: not within the limit. */
#ifdef _WIN32
#include <windows.h>
#define API __declspec(dllexport)
static void pause_(void) { Sleep(0); }
static double now(void) { return (double)GetTickCount64(); }
#else
#include <time.h>
#define API __attribute__((visibility("default")))
static void pause_(void) { struct timespec t = {0, 50000}; nanosleep(&t, 0); }
static double now(void) { struct timespec t; clock_gettime(CLOCK_MONOTONIC, &t); return t.tv_sec * 1e3 + t.tv_nsec / 1e6; }
#endif
API int Wait(volatile int* started, volatile int* done, int limitMs)
{
    double end = now() + limitMs;
    *started = 1;
    while (now() < end) { if (*done) return 1; pause_(); }
    return 0;
}
API int Add(int a, int b) { return a + b; }
static int mark;
API int Mark(int m) { return mark = m; }
API int Marked(int a) { return a + mark; }
