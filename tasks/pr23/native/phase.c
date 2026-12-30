/* phase.c: calls f(a) with the stack moved down by offset bytes. Windows: cl /nologo /O1 /LD phase.c /Fe:phaselib.dll   Linux: cc -shared -fPIC -O1 -o libphaselib.so phase.c */
#ifdef _WIN32
#include <malloc.h>
#define EXPORT __declspec(dllexport)
#else
#include <alloca.h>
#define _alloca alloca
#define EXPORT
#endif
EXPORT int phase(int (*f)(int), int a, int offset) { volatile char* p = (volatile char*)_alloca(offset + 16); p[0] = 1; return f(a) + p[0] - 1; }
