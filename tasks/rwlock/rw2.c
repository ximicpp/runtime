// Does pthread_rwlock lose a wake-up on macOS if waiting threads get signals? rw <seconds> <signals 0|1> <SA_RESTART 0|1> <threads>
// Threads take the lock for reading or writing for a short time. "Stuck" = no progress for 5 s although nobody holds the lock.
#include <pthread.h>
#include <signal.h>
#include <stdatomic.h>
#include <stdio.h>
#include <stdlib.h>
#include <unistd.h>
#include <time.h>
#ifdef OWN  // the same lock made of a mutex and condition variables, writers first
typedef struct { pthread_mutex_t m; pthread_cond_t r, w; int readers, writer, waiting; } lock_t;
static lock_t L = { PTHREAD_MUTEX_INITIALIZER, PTHREAD_COND_INITIALIZER, PTHREAD_COND_INITIALIZER, 0, 0, 0 };
static int rd(lock_t* l) { pthread_mutex_lock(&l->m); while (l->writer || l->waiting) pthread_cond_wait(&l->r, &l->m); l->readers++; return pthread_mutex_unlock(&l->m); }
static int wr(lock_t* l) { pthread_mutex_lock(&l->m); l->waiting++; while (l->writer || l->readers) pthread_cond_wait(&l->w, &l->m); l->waiting--; l->writer = 1; return pthread_mutex_unlock(&l->m); }
static int un(lock_t* l) { pthread_mutex_lock(&l->m); if (l->writer) l->writer = 0; else l->readers--; if (!l->readers) { if (l->waiting) pthread_cond_signal(&l->w); else pthread_cond_broadcast(&l->r); } return pthread_mutex_unlock(&l->m); }
#else
static pthread_rwlock_t L = PTHREAD_RWLOCK_INITIALIZER;
#define rd pthread_rwlock_rdlock
#define wr pthread_rwlock_wrlock
#define un pthread_rwlock_unlock
#endif
static atomic_long count[64], handled; static atomic_int holders, stop, state[64];
static void handler(int s) { atomic_fetch_add_explicit(&handled, 1, memory_order_relaxed); }
static void work(int n) { for (volatile int i = 0; i < n; i++) ; }
static void* run(void* p)
{
    int k = (int)(long)p; unsigned r = k + 1;
    while (!stop)
    {
        r = r * 1103515245 + 12345; int w = (r >> 16) % 4 == 0;
        state[k] = w ? 2 : 1; int e = w ? wr(&L) : rd(&L); state[k] = 0;
        if (e) { printf("lock error %d\n", e); exit(3); }
        holders++; work(w ? 300 : 100); holders--;
        if ((e = un(&L))) { printf("unlock error %d\n", e); exit(3); }
        count[k]++; work(200);
    }
    return 0;
}
int main(int c, char** a)
{
    setvbuf(stdout, 0, _IONBF, 0); int secs = atoi(a[1]), sig = atoi(a[2]), restart = atoi(a[3]), n = atoi(a[4]), gap = c > 5 ? atoi(a[5]) : 20; pthread_t t[64];
    struct sigaction sa = { .sa_handler = handler, .sa_flags = restart ? SA_RESTART : 0 }; sigaction(SIGUSR1, &sa, 0);
    for (long i = 0; i < n; i++) pthread_create(&t[i], 0, run, (void*)i);
    long last = -1; time_t start = time(0), moved = start;
    while (time(0) - start < secs)
    {
        for (int j = 0; j < 200000 / (gap + 20); j++) { if (sig) for (int i = 0; i < n; i++) pthread_kill(t[i], SIGUSR1); usleep(gap); }
        long sum = 0; for (int i = 0; i < n; i++) sum += count[i];
        if (sum != last) { last = sum; moved = time(0); }
        else if (time(0) - moved >= 5)
        {
            printf("STUCK after %ld locks, holders %d, signals %ld, states", sum, holders, handled); for (int i = 0; i < n; i++) printf(" %d", state[i]);
            sig = 0; sleep(3); long s2 = 0; for (int i = 0; i < n; i++) s2 += count[i]; printf(" | without signals %s\n", s2 != sum ? "it goes on" : "still stuck"); _exit(1);
        }
    }
    printf("ok, %ld locks, %ld signals\n", last, (long)handled); _exit(0);
}
